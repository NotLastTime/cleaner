namespace FileCleanup;

public static class ArgsParser
{
    public static CleanupOptions ParseArgs(string[] args)
    {
        var exeDir = AppContext.BaseDirectory;
        var iniPath = Path.Combine(exeDir, "Starter.ini");

        var options = new CleanupOptions();

        if (File.Exists(iniPath))
        {
            var ini = IniReader.Read(iniPath);

            if (ini.TryGetValue("Paths", out var paths))
                options.TargetPath = paths.GetValueOrDefault("TargetPath", "");

            if (ini.TryGetValue("Command", out var cmd))
            {
                if (int.TryParse(cmd.GetValueOrDefault("DaysOld"), out int days))
                    options.DaysOld = days;

                options.DryRun =
                    bool.TryParse(cmd.GetValueOrDefault("DryRun"), out bool dry) && dry;
                
                options.Recursive =
                    bool.TryParse(cmd.GetValueOrDefault("Recursive"), out bool recursive) && recursive;
            }
        }
        else
        {
            Console.Error.WriteLine("Файл Starter.ini не найден");
        }
        
        return options;
    }
}