namespace day22.Classes;

public static class Parser
{
    public static Map GetMap(string fileName)
    {
        var lines = File.ReadAllLines(fileName);

        var blankLine = lines.FirstOrDefault(x => string.IsNullOrWhiteSpace(x));

        var map = new Map();

        foreach (var line in lines)
        {
            var value = int.Parse(line);
            var secret = new Secret(value);

            map.Secrets.Add(secret);
        }

        return map;
    }
}