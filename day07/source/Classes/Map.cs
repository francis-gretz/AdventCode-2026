using NLog;

namespace day07.Classes;

public class Map(List<Node> nodes, List<Instruction> instructions)
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public List<Node> Nodes { get; set; } = nodes;

    public List<Instruction> Instructions { get; set; } = instructions;

    public void Print()
    {
        Logger.Info("Map");

        foreach (var node in Nodes)
        {
            Logger.Info($"*** {node}");
        }

        Logger.Info("");
    }

    public Node AddMissingNode(string nodeName)
    {
        var node = new Node(nodeName);
        this.Nodes.Add(node);

        // this.AddNodeInstructions();

        return node;
    }

    private void AddNodeInstructions()
    {
        throw new NotImplementedException();
    }

    public void AddMissingNodesAndInstructions()
    {
        foreach (var missingInstructions in Instructions
            .OfType<InstructionFrom>()
            .Where(i => !Nodes.Any(n => n.Name == i.Relative))
            .ToList()
            )
        {
            var node = Nodes.FirstOrDefault(n => n.Name == missingInstructions.Relative);
            if (node != null)
            {
                Nodes.Add(new Node(missingInstructions.Relative));
                Logger.Info($"*** Added node: {node}");
            }

            var instruction = new InstructionFrom(
                missingInstructions.Relative,
                missingInstructions.Name,
                new Position(missingInstructions.Delta.X * -1, missingInstructions.Delta.Y * -1)
            );

            Logger.Info($"*** Added Instruction: {instruction}");

            Instructions.Add(
                instruction
            );
        }
    }
}
