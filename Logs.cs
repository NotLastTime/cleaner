namespace FileCleanup;

public static class Logs
{
    public static void Log(string logsFilePath, string message)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(logsFilePath)!);
            var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}: {message}";
            File.AppendAllText(logsFilePath, line + Environment.NewLine);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"LOG ERROR: {ex.Message}");
        }
    }
}