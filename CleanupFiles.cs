namespace FileCleanup;

public static class CleanupFiles
{
    public static int Run(CleanupOptions options, string logsFilePath)
    {
        if (!Directory.Exists(options.TargetPath))
        {
            Logs.Log(logsFilePath, $"Ошибка: папка не существует — {options.TargetPath}");
            Logs.Log(logsFilePath, $"DEBUG: TargetPath='{options.TargetPath}'");
            return 0;
        }

        var cutoffDays = DateTime.UtcNow.AddDays((-options.DaysOld));
        
        var searchOptions = options.Recursive
            ? SearchOption.AllDirectories
            : SearchOption.TopDirectoryOnly;
        
        var files = Directory.GetFiles(
            options.TargetPath,
            "*",
            searchOptions
        );
        var deletedFilesCount = 0;

        foreach (var filePath in files)
        {
            try
            {
                var file = new FileInfo(filePath);
                file.Refresh();
                
                if (!file.Exists)
                    continue;

                var lastWriteTime = file.LastWriteTimeUtc;

                if (lastWriteTime >= cutoffDays) continue;
                
                if (options.DryRun)
                {
                    Logs.Log(logsFilePath, $"[DRY-RUN] Готов к удалению: {file.Name}");
                }
                else
                {
                    file.Delete();
                    Logs.Log(logsFilePath, $"Удалён: {file.Name}");
                }

                deletedFilesCount++;
            }
            catch (Exception ex)
            {
                Logs.Log(logsFilePath, $"ОШИБКА при удалении {filePath}: {ex.Message}");
            }
        }
        
        return deletedFilesCount;
    }
}