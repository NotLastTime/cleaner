namespace FileCleanup;

public class CleanupOptions
{
    public string TargetPath { get; set; } = string.Empty;
    public string LogsPath { get; set; } = string.Empty;
    public int DaysOld { get; set; } = 30;
    public bool DryRun { get; set; }
    public bool Recursive { get; set; }
}