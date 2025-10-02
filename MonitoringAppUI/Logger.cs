using System;
using System.IO;

public static class Logger
{
    private static readonly object _lock = new();
    private static string _currentDate = DateTime.Now.ToString("yyyy-MM-dd");
    private static string LogPath => $"Logs/monitoring_{_currentDate}.log";
    private static string TmpPath => $"_lstdt.tmp";

    public static void Write(string message) => WriteLog(" ", message);
    public static void Info(string message) => WriteLog("INFO", message);
    public static void Error(string message) => WriteLog("ERROR", message);

    public static void Temp(string temp)
    {
        using var writer = new StreamWriter(TmpPath, append: false);
        writer.Write(temp);
    }

    private static void WriteLog(string level, string message)
    {
        lock (_lock)
        {
            string nowDate = DateTime.Now.ToString("yyyy-MM-dd");
            if (nowDate != _currentDate) _currentDate = nowDate;

            string logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}";
            Console.WriteLine(logMessage); // tambahan log ke console

            Directory.CreateDirectory("Logs");
            using var writer = new StreamWriter(LogPath, append: true);
            writer.WriteLine(logMessage);
        }
    }
}
