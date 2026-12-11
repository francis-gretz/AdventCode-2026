namespace day22.Classes;

public class Secret(long InitialValue)
{
    public long InitialValue = InitialValue;

    public Dictionary<int, long> Secrets = new();

    public override string ToString()
    {
        return $"({InitialValue})";
    }
}