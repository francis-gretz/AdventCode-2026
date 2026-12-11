namespace day01.Classes;

public class ContainerId
{
    public int Id { get; set; }

    public int Count { get; set; }

    public ContainerId(int id, int count)
    {
        Id = id;
        Count = count;
    }
}


public static class Parser
{
    public static IEnumerable<ContainerId> GetMap(string fileName)
    {
        var lines = File
            .ReadAllText(fileName)
            // .ReadAllLines(fileName)
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => int.Parse(x.ToString()))
            .ToList<int>();

        var memberKeys = lines
            .GroupBy(x => x)
            .Select(grp => new ContainerId(grp.Key, grp.Count()));

        return memberKeys;
    }
}