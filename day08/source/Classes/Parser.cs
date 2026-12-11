namespace day08.Classes;

public static class Parser
{
    public static Map GetMap(string fileName)
    {
        string seed = "";
        int passwordStart = -1;
        int passwordLength = -1;

        var lines = File.ReadAllLines(fileName);

        foreach (var line in lines)
        {
            var lineParts = line.Split(":");
            if (lineParts[0] == "Seed")
            {
                seed = lineParts[1].Trim();
                continue;
            }

            if (lineParts[0] == "Password start")
            {
                passwordStart = int.Parse(lineParts[1].Trim());
                continue;
            }

            if (lineParts[0] == "Password length")
            {
                passwordLength = int.Parse(lineParts[1].Trim());
                continue;
            }
        }

        return new Map(seed, passwordStart, passwordLength);
    }
}
