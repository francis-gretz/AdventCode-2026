namespace day07.Classes;

public enum InstructionType
{
    At,
    From,
    Between
}

public abstract class Instruction
{
    public string Name = "Unknown";

    public abstract Position? GetPosition(Map map, HashSet<string> visitedNodes);

    public bool HasValue = false;

    public InstructionType InstructionType;
}
