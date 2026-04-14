namespace FileCleanup;

internal static class Program
{
    private static int Main(string[] args)
    {
        // 1. Парсим аргументы
        var options = ArgsParser.ParseArgs(args);

        // 2. Настраиваем лог
        var logsDir = Path.Combine(options.LogsPath, "logs");
        var logsFilePath = Path.Combine(logsDir, $"FileCleanup_{DateTime.Now:yyMMdd}.log");

        // 3. Логируем запуск
        Logs.Log(logsFilePath, "=== Запуск сессии ===");
        Logs.Log(
            logsFilePath,
            $"Режим: DryRun={options.DryRun}, Recursive={options.Recursive}, DaysOld={options.DaysOld}"
        );

        // 4. Запускаем очистку
        var deletedCount = CleanupFiles.Run(options, logsFilePath);

        // 5. Логируем завершение
        Logs.Log(logsFilePath,
            options.DryRun
                ? $"Очистка отменена. Файлов, готовых к удалению: {deletedCount}"
                : $"Очистка завершена. Удалено файлов: {deletedCount}");

        Logs.Log(logsFilePath, "=== Конец сессии ===");

        return 0;
    }
}

