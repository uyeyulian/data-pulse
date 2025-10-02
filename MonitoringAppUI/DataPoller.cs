using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MySqlConnector;
using Microsoft.Data.SqlClient;
using System.Data.Common;

public class DataPoller
{
    private readonly AppConfig _config;
    private readonly HttpClient _httpClient = new();
    private CancellationTokenSource _cts = new();
    private readonly string _activeDb;
    private readonly string _connStr;
    private readonly string _query;
    private string? _lstdt;

    public DataPoller(AppConfig config)
    {
        _config = config;
        _activeDb = config.Db;
        _connStr = _activeDb switch
        {
            "MariaDB" => config.Database.MariaDB,
            "SqlServer" => config.Database.SqlServer,
            _ => throw new InvalidOperationException($"Unsupported DB type: {_activeDb}")
        };
        _query = config.Sql.Query;
    }

    public void Start()
    {
        _cts = new CancellationTokenSource();
        Task.Run(() => PollLoop(_cts.Token));
        Logger.Info($"Polling started using {_activeDb}.");
        Logger.Write("=========================");
        Logger.Write(" Datacom Solusindo @2025");
        Logger.Write("=========================");
    }

    public void Stop()
    {
        _cts.Cancel();
        Logger.Info("Polling stopped.");
    }

    private async Task PollLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                _lstdt = ConfigReader.CheckDate(sec: _config.Polling.IntervalSeconds);
                string data = await QueryDatabaseAsync();
                await SendToApiWithRetryAsync(data);
            }
            catch (Exception ex)
            {
                Logger.Error($"Polling error: {ex.Message}");
            }

            await Task.Delay(TimeSpan.FromSeconds(_config.Polling.IntervalSeconds), token);
        }
    }

    private async Task<List<Dictionary<string, object>>> ReadRowsAsync(DbDataReader reader)
    {
        var rows = new List<Dictionary<string, object>>();
        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = reader.GetValue(i);
            }
            rows.Add(row);
        }
        return rows;
    }

    private async Task<string> QueryDatabaseAsync()
    {
        Logger.Info($"Querying {_activeDb}...");
        string _fQuery = _query.Replace("<replace>", _lstdt);
        Logger.Info($"Execute Query {_fQuery}");

        if (string.IsNullOrWhiteSpace(_fQuery) || !IsSelectQuery(_fQuery))
        {
            Logger.Error("Only SELECT queries are allowed.");
            return "[]";
        }

        List<Dictionary<string, object>> rows;

        if (_activeDb == "MariaDB")
        {
            using var conn = new MySqlConnection(_connStr);
            await conn.OpenAsync();
            using var cmd = new MySqlCommand(_fQuery, conn);
            using var reader = await cmd.ExecuteReaderAsync();
            rows = await ReadRowsAsync(reader);
        }
        else // SqlServer
        {
            using var conn = new SqlConnection(_connStr);
            await conn.OpenAsync();
            using var cmd = new SqlCommand(_fQuery, conn);
            using var reader = await cmd.ExecuteReaderAsync();
            rows = await ReadRowsAsync(reader);
        }

        return System.Text.Json.JsonSerializer.Serialize(rows);
    }
    
    private bool IsSelectQuery(string query)
    {
        // Simple check: starts with "select" (case-insensitive, ignoring whitespace)
        var trimmed = query.TrimStart();
        return trimmed.StartsWith("select", StringComparison.OrdinalIgnoreCase);
    }

    private async Task SendToApiWithRetryAsync(string data)
    {
        if (string.IsNullOrEmpty(data) || data.Trim() == "[]")
        {
            Logger.Info("No data to send to API.");
            return;
        }

        Logger.Info("Sending data to API...");
        for (int attempt = 1; attempt <= 3; attempt++)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, _config.Api.Url);
                var content = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(new { data = System.Text.Json.JsonSerializer.Deserialize<object>(data) }),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );
                request.Content = content;

                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                if (response.IsSuccessStatusCode)
                {
                    Logger.Info($"API response: {response.StatusCode}");
                    Logger.Temp(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.000")); // update setelah sukses
                    return;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"HTTP error (attempt {attempt}): {ex.Message}");
            }

            await Task.Delay(1000 * attempt);
        }

        Logger.Error("Failed to send data after 3 attempts.");
    }
}