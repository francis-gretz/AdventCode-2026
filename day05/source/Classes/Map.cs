namespace day05.Classes;

public class Map(List<Operation> operations)
{
    public List<Operation> Operations { get; set; } = operations;

    public void Print()
    {
        foreach (var op in Operations)
        {
            op.Print();
        }
    }
}
