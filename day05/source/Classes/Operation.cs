using System.Text;
using NLog;

namespace day05.Classes;

public class Operation
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public OperationType Type { get; set; }

    public int? Operator1 { get; set; }

    public int? Operator2 { get; set; }

    public Operation(OperationType operationType, int? operator1, int? operator2)
    {
        Type = operationType;
        Operator1 = operator1;
        Operator2 = operator2;
    }

    public override string ToString()
    {
        if (Type == OperationType.Octal)
        {
            return "[oct]";
        }
        if (Type == OperationType.BackSpace)
        {
            return "[bksp]";
        }

        var sb = new StringBuilder();

        sb.Append('[');

        if (Type == OperationType.Multiply)
        {
            sb.Append('*');
        }
        if (Type == OperationType.Divide)
        {
            sb.Append('/');
        }

        if (Operator1 != null)
        {
            sb.Append($"{Operator1}");
        }
        if (Operator2 != null)
        {
            sb.Append($"->{Operator2}");
        }

        sb.Append(']');

        return sb.ToString();
    }

    public void Print()
    {
        Logger.Info(this);
    }
}
