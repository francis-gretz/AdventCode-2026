using NLog;

namespace day07.Classes;

public static class Parser
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    private static List<Node> nodes = [];

    private static List<Instruction> instructions = [];

    public static Map GetMap(string fileName)
    {
        Logger.Info($"*** GetMap using file: '{fileName}'");

        var lines = File
            .ReadAllLines(fileName);

        nodes = [];
        instructions = [];

        foreach (var line in lines)
        {
            if (line.Contains(" at "))
            {
                AddAtInstruction(line);
                continue;
            }

            if (line.Contains(" from "))
            {
                AddFromInstruction(line);
                continue;
            }

            if (line.Contains(" between "))
            {
                AddBetweenInstruction(line);
                continue;
            }
        }

        return new Map(nodes, instructions);
    }

    private static void AddAtInstruction(string line)
    {
        var parts = line.Split(" is ");
        var name = parts[0];
        var relativePart = parts[1].Replace("at ", "");
        var relatives = relativePart.Split(",");
        var position = new Position(int.Parse(relatives[0]), int.Parse(relatives[1]));

        var node = nodes.FirstOrDefault(n => n.Name == name);
        if (node == null)
        {
            node = new Node(name);
            nodes.Add(node);
        }

        node.Position = position;
    }

    private static void AddBetweenInstruction(string line)
    {
        var parts = line.Split(" is ");
        var name = parts[0];
        var relativePart = parts[1].Replace("between ", "");
        var relatives = relativePart.Split(" and");

        var node = nodes.FirstOrDefault(n => n.Name == name);
        if (node == null)
        {
            node = new Node(name);
            nodes.Add(node);
        }

        var instruction = new InstructionBetween(name, relatives[0], relatives[1]);

        instructions.Add(instruction);
    }

    private static void AddFromInstruction(string line)
    {
        var parts = line.Split(" is ");
        var name = parts[0];
        var relativesPart = parts[1].Split(" from ");

        var relative = relativesPart[1];
        var relatives = relativesPart[0].Split(",");
        var delta = new Position(int.Parse(relatives[0]), int.Parse(relatives[1]));

        var node = nodes.FirstOrDefault(n => n.Name == name);
        if (node == null)
        {
            node = new Node(name);
            nodes.Add(node);
        }

        var instruction = new InstructionFrom(name, relative, delta);

        instructions.Add(instruction);
    }

    public static string RepeatText(string str, int numTabs)
    {
        IEnumerable<string> tabs = Enumerable.Repeat(str, numTabs);
        return (numTabs > 0)
            ? tabs.Aggregate((sum, next) => sum + next)
            : "";
    }
}
