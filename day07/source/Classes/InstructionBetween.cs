namespace day07.Classes;

public class InstructionBetween : Instruction
{
    public string RelativeA { get; set; }

    public string RelativeB { get; set; }

    public Position? Position { get; set; }

    public InstructionBetween(string name, string relativeA, string relativeB)
    {
        Name = name.Trim();
        RelativeA = relativeA.Trim();
        RelativeB = relativeB.Trim();
        InstructionType = InstructionType.Between;
    }

    public override Position? GetPosition(Map map, HashSet<string> visitedNodes)
    {
        if (Position is not null)
        {
            return Position;
        }

        var pos = InstructionUtils.GetBetween(map, RelativeA, RelativeB);
        if (Position != null){
            HasValue = true;
            Position = pos;
        }

        return Position;
    }

    public override string ToString()
    {
        return $"{Name} is between {RelativeA}, {RelativeB}";
    }
}
