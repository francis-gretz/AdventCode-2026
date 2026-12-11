namespace day07.Classes;

public class InstructionFrom : Instruction
{
    public string Relative { get; set; }

    public Position Delta { get; set; }

    public Position? Position { get; set; }

    public InstructionFrom(string name, string relative, Position delta)
    {
        Name = name.Trim();
        Relative = relative.Trim();
        Delta = delta;
        InstructionType = InstructionType.From;
    }

    public override Position? GetPosition(Map map, HashSet<string> visitedNodes)
    {
        if (Position is not null)
        {
            return Position;
        }

        var pos = InstructionUtils.GetFrom(map, Relative, Delta, visitedNodes);
        visitedNodes.Add(this.Name);
        
        if (pos != null)
        {
            HasValue = true;
            Position = pos;
        }

        return Position;
    }

    public override string ToString()
    {
        return $"{Name} is {Delta} from {Relative}";
    }
}
