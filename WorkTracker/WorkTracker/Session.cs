using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Globalization;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Hosting;
using Microsoft.Data.SqlClient.DataClassification;

namespace WorkTracker.Data;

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

public sealed class NewProject
{
    public string Name { get; init; } = string.Empty;
    public string? ResponsibleLogin { get; init; } //для CRUD = null сервер буде брати поточного користувача
    public bool IsLinear { get; init; }
    public bool IsDynamicDates { get; init; }
    public DateTime? Start { get; init; } //тільки при IsDynamicDates = false
    public DateTime? End { get; init; }
    public bool IsLimited { get; init; }
    public int? MaxTasks { get; init; } // тільки при IsLimited = true
    public int? MaxSubtasks { get; init; }
    public IReadOnlyCollection<int> MemberIds { get; init; } = Array.Empty<int>(); //без відповідаючиого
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

public static partial class DbApi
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
        while (await read.ReadAsync(cToken))
        {
            list.Add(ReadProject(read));
        }
        return list;
    }

    private static ProjectInfo ReadProject(SqlDataReader read)
    {
        int iStart = read.GetOrdinal("project_start"),
            iEnd = read.GetOrdinal("project_end");
        int iMaxT = read.GetOrdinal("max_tasks"),
            iMaxS = read.GetOrdinal("max_subtasks");
        return new ProjectInfo
            (
                read.GetInt32(read.GetOrdinal("project_id")),
                read.GetString(read.GetOrdinal("project_name")),
                read.GetBoolean(read.GetOrdinal("is_secure")),
                read.GetBoolean(read.GetOrdinal("is_linear")),
                read.GetBoolean(read.GetOrdinal("is_dynamic_date")),
                read.GetBoolean(read.GetOrdinal("is_limited")),
                read.IsDBNull(iStart) ? null : read.GetDateTime(iStart),
                read.IsDBNull(iEnd) ? null : read.GetDateTime(iEnd),
                read.IsDBNull(iMaxT) ? null : Convert.ToInt32(read.GetValue(iMaxT)),
                read.IsDBNull(iMaxS) ? null : Convert.ToInt32(read.GetValue(iMaxS))
            );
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

    public static async Task<DataTable> GetEmployeesAsync(CancellationToken cToken = default)
    {
        await using var connect = await OpenAsync(cToken);
        await using var cmd = new SqlCommand("dbo.usp_GetEmployees", connect) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@token", SqlDbType.VarBinary, 32).Value = RequireToken();

        await using var returnResult = await cmd.ExecuteReaderAsync(cToken);
        var table = new DataTable();
        table.Load(returnResult);
        return table;
    }

    public static async Task<ProjectInfo> CreateProjectAsync(NewProject proj, CancellationToken cToken = default)
    {
        await using var connect = await OpenAsync(cToken);
        await using var cmd = new SqlCommand("dbo.usp_CreateProject", connect) { CommandType = CommandType.StoredProcedure };

        var parameter = cmd.Parameters;

        parameter.Add("@token", SqlDbType.VarBinary, 32).Value = RequireToken();
        parameter.Add("@name", SqlDbType.NVarChar, 200).Value = proj.Name;
        parameter.Add("@responsible_login", SqlDbType.NVarChar, 50).Value = (object?)proj.ResponsibleLogin ?? DBNull.Value;
        parameter.Add("@is_linear", SqlDbType.Bit).Value = proj.IsLinear;
        parameter.Add("@is_dynamic_dates", SqlDbType.Bit).Value = proj.IsDynamicDates;
        parameter.Add("@project_start", SqlDbType.Date).Value = (object?)proj.Start?.Date ?? DBNull.Value;
        parameter.Add("@project_end", SqlDbType.Date).Value = (object?)proj.End?.Date ?? DBNull.Value;
        parameter.Add("@is_limited", SqlDbType.Bit).Value = proj.IsLimited;
        parameter.Add("@max_tasks", SqlDbType.Int).Value = (object?)proj.MaxTasks ?? DBNull.Value;
        parameter.Add("@max_subtasks", SqlDbType.Int).Value = (object?)proj.MaxSubtasks ?? DBNull.Value;

        //Працівники передаються одним табличним параметром через dbo.IdList
        var members = new DataTable();
        members.Columns.Add("id", typeof(int));
        foreach (var id in proj.MemberIds.Distinct()) members.Rows.Add(id);
        var typeValueProj = parameter.Add("@members", SqlDbType.Structured);
        typeValueProj.TypeName = "dbo.IdList";
        typeValueProj.Value = members;

        await using var readResult = await cmd.ExecuteReaderAsync(cToken);
        if (!await readResult.ReadAsync(cToken))
            throw new InvalidOperationException("usp_CreateProject не повернула дані.");
        return ReadProject(readResult);
    }

    public static Task<DataTable> GetProjectMembersAsync(int projectId, CancellationToken cToken = default) => 
        QueryTableAsync("dbo.usp_GetProjectMembers", projectId, null, null, cToken);


    public static Task<DataTable> GetWorkItemsAsync(int projectId, CancellationToken cToken = default) =>
        QueryTableAsync("dbo.usp_GetWorkItems", projectId, null, null, cToken);

    public static Task<DataTable> SaveWorkItemsAsync(int projectId, DataTable items, IReadOnlyCollection<int> deletedIds, CancellationToken cToken = default) =>
        QueryTableAsync("dbo.usp_SaveWorkItems", projectId, items, deletedIds, cToken);
    
    private static async Task<DataTable> QueryTableAsync(string procedure, int projectId, DataTable? items, IReadOnlyCollection<int> deletedIds, CancellationToken cToken)
    {
        await using var connect = await OpenAsync(cToken);
        await using var cmd = new SqlCommand(procedure, connect) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@token", SqlDbType.VarBinary, 32).Value = RequireToken();
        cmd.Parameters.Add("@project_id", SqlDbType.Int).Value = projectId; 

        if (items is not null)
        {
            var itemsParam = cmd.Parameters.Add("@items", SqlDbType.Structured);
            itemsParam.TypeName = "dbo.WorkItemSave";
            itemsParam.Value = items;

            var ids = new DataTable();
            ids.Columns.Add("id", typeof(int));
            foreach (var id in (deletedIds ?? Array.Empty<int>()).Distinct()) 
                ids.Rows.Add(id);
            var deletedParam = cmd.Parameters.Add("@deleted", SqlDbType.Structured);
            deletedParam.TypeName = "dbo.IdList";
            deletedParam.Value = ids;
        }

        await using var reader = await cmd.ExecuteReaderAsync(cToken);
        var table = new DataTable();
        table.Load(reader);
        return table;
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