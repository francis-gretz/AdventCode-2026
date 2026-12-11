namespace day07.Classes;

public class InstructionAt : Instruction
{
    public Position Position { get; set; }

    public InstructionAt(string name, Position position)
    {
        Name = name.Trim();
        Position = position;
        HasValue = true;
        InstructionType = InstructionType.At;
    }

    public override Position GetPosition(Map map, HashSet<string> visitedNodes)
    {
        return Position;
    }

    public override string ToString()
    {
        return $"{Name} at {Position.X},{Position.Y}";
    }

}
