namespace FileCleanup;

public static class IniReader
{
    public static Dictionary<string, Dictionary<string, string>> Read(string path)
    {
        var result = new Dictionary<string, Dictionary<string, string>>();
        var currentSection = "";

        foreach (var rawLine in File.ReadAllLines(path))
        {
            var line = rawLine.Trim();

            if (string.IsNullOrWhiteSpace(line) || line.StartsWith(";"))
                continue;

            if (line.StartsWith("[") && line.EndsWith("]"))
            {
                currentSection = line[1..^1];
                result[currentSection] = new Dictionary<string, string>();
                continue;
            }

            var parts = line.Split('=', 2);
            if (parts.Length == 2 && result.ContainsKey(currentSection))
                result[currentSection][parts[0].Trim()] = parts[1].Trim();
        }

        return result;
    }
}