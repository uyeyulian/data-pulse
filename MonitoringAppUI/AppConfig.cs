public class AppConfig
{
    public string Mode { get; set; } = "polling"; // default
    public string Db { get; set; } = "MariaDB";
    public DbConnectionStrings Database { get; set; } = new();
    public ApiConfig Api { get; set; } = new();
    public PollingConfig Polling { get; set; } = new();
    public SqlConfig Sql { get; set; } = new();
    public KafkaConfig Kafka { get; set; } = new();
}

public class DbConnectionStrings
{
    public string MariaDB { get; set; } = "";
    public string SqlServer { get; set; } = "";
}

public class ApiConfig
{
    public string Url { get; set; } = "";
}

public class PollingConfig
{
    public int IntervalSeconds { get; set; } = 30;
}

public class SqlConfig
{
    public string Query { get; set; } = "";
}

public class KafkaConfig
{
    public string BootstrapServers { get; set; } = "";
    public string Topic { get; set; } = "";
    public string GroupId { get; set; } = "csharp-consumer";
}
