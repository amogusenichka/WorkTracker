using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Globalization;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Hosting;

namespace WorkTracker;

public enum AppState { Disconnected, Connected, LoggedIn, ProjectOpen }

public sealed record EmployeeInfo(
    int EmployeeId, string Login, string AccessRole, int AccessLevel,
    string BusinessRoleUk, string BusinessRoleEn)
{
    public string BusinessRole(CultureInfo culture) =>
        culture.TwoLetterISOLanguageName == "uk" ? BusinessRoleUk : BusinessRoleEn;
}

public sealed record ProjectInfo(int ProjectId, string Name, bool IsSecure, bool IsLinear, bool IsDynamicDates, bool IsLimited,
    DateTime? Start, DateTime? End, int? MaxTasks, int? MaxSubtasks)
{
    public override string ToString() => Name; // combobox відображає назву
}

public sealed record LoginResult(EmployeeInfo Employee, byte[] Token, DateTime ExpiresAt);

// постійного відкриого підключення немає. кожен запит відкриває коротке підключення.
// через збережену строку підключення, оскільки це дешево, а потім передає токен у процедуру
public static class DbSession
{
    public static string? Server { get; private set; }
    public static string? ConnectionString { get; private set; }
    public static byte[]? Token { get; private set; }
    public static DateTime? TokenExpiresAt { get; private set; }
    public static EmployeeInfo? Employee { get; private set; }
    public static ProjectInfo? CurrentProject { get; private set; }

    public static int AccessLevel => Employee?.AccessLevel ?? 0;

    //час життя токена на клієнті не перевіряється, бо часи клієнта та сервера можуть розрізнятися
    //це може підтвердити сервер, оскільки помилка 50002 відповідає надібності повторного входу
    public static AppState State =>
        ConnectionString is null ? AppState.Disconnected :
        Token is null ? AppState.Connected :
        CurrentProject is null ? AppState.LoggedIn :
        AppState.ProjectOpen;

    public static event EventHandler? Changed;

    //зберігає підключення до серверу
    public static void SetConnection(string server, string connectionString)
    {
        Server = server;
        ConnectionString = connectionString;
        Token = null;
        TokenExpiresAt = null;
        Employee = null;
        CurrentProject = null;
        Changed?.Invoke(null, EventArgs.Empty);
    }

    //зберігає вхід
    public static void SetLogin(EmployeeInfo employee, byte[] token, DateTime expiresAt)
    {
        Employee = employee;
        Token = token;
        TokenExpiresAt = expiresAt;
        CurrentProject = null;
        Changed?.Invoke(null, EventArgs.Empty);
    }
    
    //зберігає вибір проєкту
    public static void SetProject(ProjectInfo? project)
    {
        CurrentProject = project;
        Changed?.Invoke(null, EventArgs.Empty);
    }

    //вихід користувача залишає підключення до серверу
    public static void ClearUser()
    {
        Token = null;
        TokenExpiresAt = null;
        Employee = null;
        CurrentProject = null;
        Changed?.Invoke(null, EventArgs.Empty);
    }

    public static void Clear()
    {
        Server = null;
        ConnectionString = null;
        ClearUser();
    }

}

public static class DbApi
{
    private static async Task<SqlConnection> OpenAsync(CancellationToken cToken)
    {
        var cString = DbSession.ConnectionString ??
            throw new InvalidOperationException("Немає підключення до сервера.");
        var connect = new SqlConnection(cString);
        await connect.OpenAsync(cToken);
        return connect;
    }

    private static byte[] RequireToken() =>
        DbSession.Token ??
        throw new InvalidOperationException("Немає активно сесії.");

    public static async Task<LoginResult> LoginAsync(string login, string password, CancellationToken cToken = default)
    {
        await using var connect = await OpenAsync(cToken);
        await using var cmd = new SqlCommand("dbo.usp_Login", connect)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
        cmd.Parameters.Add("@password", SqlDbType.NVarChar, 100).Value = password;
        cmd.Parameters.Add("@client_host", SqlDbType.NVarChar, 128).Value = Environment.MachineName;
        cmd.Parameters.Add("@os_user", SqlDbType.NVarChar, 128).Value = Environment.UserName;

        await using var read = await cmd.ExecuteReaderAsync(cToken);
        if (!await read.ReadAsync(cToken))
            throw new InvalidOperationException("usp_Login не повернула дані.");

        var employee = new EmployeeInfo(
            read.GetInt32(read.GetOrdinal("employee_id")),
            read.GetString(read.GetOrdinal("login")),
            read.GetString(read.GetOrdinal("access_role")),
            read.GetByte(read.GetOrdinal("access_level")),
            read.GetString(read.GetOrdinal("business_role_uk")),
            read.GetString(read.GetOrdinal("business_role_en"))
            );

        var token = read.GetFieldValue<byte[]>(read.GetOrdinal("token"));
        var expires = read.GetDateTime(read.GetOrdinal("expires_at"));
        return new LoginResult(employee, token, expires);
    }

    public static async Task<List<ProjectInfo>> GetMyProjectsAsync(CancellationToken cToken = default)
    {
        await using var connect = await OpenAsync(cToken);
        await using var cmd = new SqlCommand("dbo.usp_GetMyProjects", connect) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@token", SqlDbType.VarBinary, 32).Value = RequireToken();

        var list = new List<ProjectInfo>();
        await using var read = await cmd.ExecuteReaderAsync(cToken);
        int iStart = read.GetOrdinal("project_start"), iEnd = read.GetOrdinal("project_end");
        int maxTasks = read.GetOrdinal("max_tasks"), maxSub = read.GetOrdinal("max_subtasks"); ;
        while (await read.ReadAsync(cToken))
        {
            list.Add(new ProjectInfo(
                read.GetInt32(read.GetOrdinal("project_id")),
                read.GetString(read.GetOrdinal("project_name")),
                read.GetBoolean(read.GetOrdinal("is_secure")),
                read.GetBoolean(read.GetOrdinal("is_linear")),
                read.GetBoolean(read.GetOrdinal("is_dynamic_date")),
                read.GetBoolean(read.GetOrdinal("is_limited")),
                read.IsDBNull(iStart) ? null : read.GetDateTime(iStart),
                read.IsDBNull(iEnd) ? null : read.GetDateTime(iEnd),
                read.IsDBNull(maxTasks) ? null : read.GetByte(maxTasks),
                read.IsDBNull(maxSub) ? null : read.GetByte(maxSub)
                )
                );
        }
        return list;
    }

    //якщо сервер недоступний - токен закінчується сам
    public static async Task LogoutAsync()
    {
        var token = DbSession.Token;
        if (token is null || DbSession.ConnectionString is null) return;
        try
        {
            using var cTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            await using var connect = await OpenAsync(cTokenSource.Token);
            await using var cmd = new SqlCommand("dbo.usp_Logout", connect) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add("@token", SqlDbType.VarBinary, 32).Value = token;
            await cmd.ExecuteNonQueryAsync(cTokenSource.Token);
        }
        catch { /* тут щось можна додати мабуть... */}
    }

    //налаштування після змін серверу, зберігається тільки адреса - усе інше не зберігається.

    public sealed class AppSettings
    {
        public string? LastServer { get; set; }

        private static string FilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WorkTracker", "settings.json");


        public static AppSettings Load()
        {
            try { return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new(); }
            catch { return new(); }
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath, JsonSerializer.Serialize(this));
            }
            catch { /* налаштування не критичні, ну і повідомлення так саме не критичне */}
        }
    }
}