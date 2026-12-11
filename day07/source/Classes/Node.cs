using System.Text;
using NLog;

namespace day07.Classes;

public class Node(string name)
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public string Name = name;

    public Position? Position
    {
        get;
        set
        {
            field = value;
            Logger.Info($"---> SetPosition - Name: {Name} - Position: {value}");
        }
    }

    public override string ToString()
    {
        var sb = new StringBuilder();

        sb.AppendLine($"{Name}");
        // foreach (var instr in Instructions)
        // {
        //     sb.AppendLine($"  - {instr}");
        // }

        return sb.ToString();
    }

    private Position? InternalGetPosition(Map map, HashSet<string> visitedNodes)
    {
        if (Position != null)
        {
            return Position;
        }

        Logger.Info($"---InternalGetPosition - Name: {this.Name}");
        Logger.Info($"---InternalGetPosition - visitedNodes: ({string.Join(", ", visitedNodes)})");

        // At, or already computed
        foreach (var instruction in map.Instructions.Where(i => i.Name == this.Name && i.HasValue))
        {
            var pos = instruction.GetPosition(map, CloneAndAddCurrentNode(visitedNodes));
            if (pos != null)
            {
                Position = pos;
                return Position;
            }
        }

        // From
        HashSet<string> visitedNodesWithCurrent = CloneAndAddCurrentNode(visitedNodes);
        foreach (var instruction in map.Instructions
            .OfType<InstructionFrom>()
            .Where(x => x.Name == this.Name
                && !visitedNodes.Contains(x.Name)
                && !visitedNodes.Contains(x.Relative)
            ))
        {
            Position? pos = null;
            var relativeNode = map.Nodes.FirstOrDefault(x => x.Name == instruction.Relative);
            if (relativeNode == null)
            {
                relativeNode = map.AddMissingNode(instruction.Relative);
            }

            pos = relativeNode.GetPosition(map, visitedNodesWithCurrent);
            if (pos != null)
            {
                Position = PositionHelpers.GetFrom(pos, instruction.Delta);
                return Position;
            }

            pos = instruction.GetPosition(map, visitedNodesWithCurrent);
            if (pos != null)
            {
                Position = PositionHelpers.GetFrom(pos, instruction.Delta);
                return Position;
            }
        }

        // Between
        foreach (var instruction in map.Instructions
            .OfType<InstructionBetween>()
            .Where(i => i.Name == this.Name))
        {
            var pos = instruction.GetPosition(map, visitedNodesWithCurrent);
            if (pos != null)
            {
                Position = pos;
                return Position;
            }
        }

        return null;
    }


    public Position? GetPosition(Map map, HashSet<string> visitedNodes)
    {
        if (Position != null)
        {
            return Position;
        }

        var pos = InternalGetPosition(map, visitedNodes);
        if (pos != null)
        {
            Position = pos;
            return pos;
        }

        // No instructions for current node
        var hasInstructions = map.Instructions
            .OfType<InstructionFrom>()
            .Any(n => n.Name == this.Name
                    && !visitedNodes.Contains(n.Relative));

        if (!hasInstructions)
        {
            // No position found, reverse relatives
            var nextInstructions = map.Instructions
                .OfType<InstructionFrom>()
                .Where(x => x.Relative == this.Name
                         && x.Name is not null
                         && !visitedNodes.Contains(x.Name)
                         && !visitedNodes.Contains(x.Relative))
                .ToList();

            foreach (var instruction in nextInstructions)
            {
                // Relative node does not exits
                var nameR = instruction.Relative;

                InstructionFrom reverseInstruction = new(
                    nameR,
                    instruction.Name,
                    new Position(instruction.Delta.X * -1, instruction.Delta.Y * -1)
                );

                map.Instructions.Add(
                    reverseInstruction
                );

                Logger.Info($"****** Create reverse Instruction: {reverseInstruction}");
            }
        }

        return InternalGetPosition(map, visitedNodes);
    }

    private HashSet<string> CloneAndAddCurrentNode(HashSet<string> visitedNodes)
    {
        return
        [
            .. visitedNodes,
            this.Name!
        ];
    }
}
