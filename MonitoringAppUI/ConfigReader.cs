using System.IO;
using System.Text.Json;

public static class ConfigReader
{
    public static AppConfig Load(string path = "config.json")
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Missing config file: {path}");

        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<AppConfig>(json)!;
    }

    public static string CheckDate(string path = "_lstdt.tmp", int sec = 30)
    {
        if (!File.Exists(path))
        {
            return DateTime.Now.AddSeconds(-sec).ToString("yyyy-MM-dd HH:mm:ss.000");
        }

        var lastDate = File.ReadAllText(path).Trim();
        if (string.IsNullOrEmpty(lastDate))
            return DateTime.Now.AddSeconds(-sec).ToString("yyyy-MM-dd HH:mm:ss.000");

        return lastDate;
    }
}