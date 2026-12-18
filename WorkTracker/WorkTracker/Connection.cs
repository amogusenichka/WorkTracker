using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Data;
using System.Net;
using System.Linq.Expressions;

namespace WorkTracker.Data;

public static class DbConfig
{
    public const string DatabaseName = "WorkTracker";
    public const string ServiceLogin = "WorkTracker";
    public const string ServicePassword = "WorkTracker"; //винести з коду у конфіг або змінну
    public const int ConnectTimeoutSeconds = 5;
}
public enum ConnectionError
{ 
    None,
    ServerEmpty,
    ServerFormatInvalid,
    ServerUnreachable,
    Timeout,
    ServiceLoginFailed,
    DatabaseNotFound,
    NoExecutePermission,
    SchemaNotInstalled,
    Cancelled,
    Unknown
}

public sealed class ConnectionCheckResult
{
    public bool Success { get; init; }
    public ConnectionError Error { get; init; }
    public string? NormalizedServer { get; init; } // адреса у форматі яку розуміє SQL Server
    public string? ConnectionString { get; init; } // тільки при успішній перевірці, бо містить пароль
    public string? TechnicalDetails { get; init; } // для логування, не для користувача
}

public static class DBSession
{
    public static string? ConnectionString { get; private set; } // заповнюється при успішній перевірці. Потім сюди додається токен сесії, права та роль.
}

public static class ServerAddress
{
    private static readonly Regex HostRx =
        new(@"^[A-Za-z0-9]([A-Za-z0-9._-]*[A-Za-z0-9]?$)", RegexOptions.Compiled);
    private static readonly Regex DottedQuadRx =
        new(@"^\d{1,3}(\.\d{1,3}){3}$", RegexOptions.Compiled);
    private static readonly Regex InstanceRx =
        new(@"^[A-Za-z0-9_$#]+$", RegexOptions.Compiled);

    public static bool TryNormalize(string? input, out string dataSource, out ConnectionError error)
    {
        dataSource = string.Empty;
        error = ConnectionError.None;

        var server = (input ?? string.Empty).Trim();
        if (server.Length == 0)
        {
            error = ConnectionError.ServerEmpty;
            return false;
        }

        //іменований екземпляр SQL Server, без порту
        int slash = server.IndexOf('\\');
        if (slash >= 0)
        {
            var host = server[..slash];
            var instance = server[(slash + 1)..];
            if (!IsHost(host) || !InstanceRx.IsMatch(instance))
            {
                error = ConnectionError.ServerFormatInvalid;
                return false;
            }
            dataSource = $"{host}\\{instance}";
            return true;
        }

        string hostPart = server;
        int? port = null;
        int sep = server.LastIndexOfAny(new[] { ':', ',' });
        if (sep >= 0)
        {
            hostPart = server[..sep];
            if (!int.TryParse(server[(sep + 1)..], out int portValue) || portValue < 1 || portValue > 65535)
            {
                error = ConnectionError.ServerFormatInvalid;
                return false;
            }
            port = portValue;
        }
        
        if (!IsHost(hostPart))
        {
            error = ConnectionError.ServerFormatInvalid;
            return false;
        }
        dataSource = port is null ? hostPart : $"{hostPart},{port.Value}";
        return true;
    }

    private static bool IsHost(string host)
    {
        if (host is "." or "localhost")
            return true;
        if (DottedQuadRx.IsMatch(host))
            return IPAddress.TryParse(host, out _); // забороняє 999.1.1.1
        return HostRx.IsMatch(host); 
    }
}

public static class DbGateway
{
    public static string BuildConnectionString(string dataSource) =>
        new SqlConnectionStringBuilder
        {
            DataSource = dataSource,
            InitialCatalog = DbConfig.DatabaseName,
            UserID = DbConfig.ServiceLogin,
            Password = DbConfig.ServicePassword,
            ConnectTimeout = DbConfig.ConnectTimeoutSeconds,
            Encrypt = true,
            TrustServerCertificate = true,
            // канал шифрується, у локального серверсу звично є свій самопідписаний сертифікат
            // але можна додати перевірку сертифіката сервера у майбутніх розробках.
            ApplicationName = "WorkTracker"
        }.ConnectionString;
    
    private enum CheckPhase { Connecting, Ping }

    public static async Task<ConnectionCheckResult> CheckServerAsync(string? serverInput, CancellationToken cToken = default)
    {
        if (!ServerAddress.TryNormalize(serverInput, out var dataSource, out var formatError))
            return Fail(formatError);

        var connectionString = BuildConnectionString(dataSource);
        var phase = CheckPhase.Connecting;
        try
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cToken);

            phase = CheckPhase.Ping;
            await using var cmd = new SqlCommand("dbo.usp_Ping", connection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = DbConfig.ConnectTimeoutSeconds
            };
            await cmd.ExecuteScalarAsync(cToken);

            return new ConnectionCheckResult
            {
                Success = true,
                NormalizedServer = dataSource,
                ConnectionString = connectionString
            };
        }
        catch (OperationCanceledException)
        {
            return Fail(ConnectionError.Cancelled);
        }
        catch (SqlException) when (cToken.IsCancellationRequested)
        {
            return Fail(ConnectionError.Cancelled);
        }
        catch (SqlException ex)
        {
            return Fail(ClassifySqlException(ex, phase), Describe(ex, dataSource, phase));
        }
        catch (Exception ex)
        {
            // не SqlException: наприклад, не завантажився пакет Microsoft.Data.SqlClient
            return Fail(ConnectionError.Unknown, $"Server: {dataSource}\n{ex}");
        }
    }

    private static ConnectionError ClassifySqlException(SqlException ex, CheckPhase phase) => ex.Number switch
    {
        18456 => ConnectionError.ServiceLoginFailed,
        4060 => ConnectionError.DatabaseNotFound,
        -2 => ConnectionError.Timeout,
        229 => ConnectionError.NoExecutePermission,
        2812 => ConnectionError.SchemaNotInstalled,
        _ when phase == CheckPhase.Connecting => ConnectionError.ServerUnreachable,
        _ => ConnectionError.Unknown
    };

    private static string Describe(SqlException ex, string dataSource, CheckPhase phase)
    {
        var stringBuilder = new StringBuilder();
        stringBuilder.AppendLine($"Server: {dataSource}");
        stringBuilder.AppendLine($"Phase: {phase}");
        stringBuilder.AppendLine($"Number: {ex.Number}, Class: {ex.Class}, State: {ex.State}");
        foreach (SqlError e in ex.Errors)
            stringBuilder.AppendLine($"[{e.Number}] {e.Message}");
        if (ex.InnerException is not null)
            stringBuilder.AppendLine($"Inner: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
        return stringBuilder.ToString();
    }

    private static ConnectionCheckResult Fail(ConnectionError error, string? details = null) =>
        new() { Success = false, Error = error, TechnicalDetails = details };
}