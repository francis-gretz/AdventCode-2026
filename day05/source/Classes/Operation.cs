using System.Text;
using NLog;

namespace day05.Classes;

public class Operation
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public OperationType Type { get; set; }

    public nuint? Operator1 { get; set; }

    public nuint? Operator2 { get; set; }

    public Operation(OperationType operationType, nuint? operator1, nuint? operator2)
    {
        Type = operationType;
        Operator1 = operator1;
        Operator2 = operator2;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();

        sb.Append($"(Type: {Type}");
        if (Operator1 != null)
        {
            sb.Append($" - Op1: {Operator1}");
        }
        if (Operator2 != null)
        {
            sb.Append($" - Op2: {Operator2}");
        }

        sb.Append(')');

        return sb.ToString();
    }

    public void Print()
    {
        Logger.Info(this);
    }
}
