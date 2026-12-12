using NLog;

namespace day05.Classes;

public static class OperationUtils
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static int ApplyOperator(int value, Operation operation)
    {
        // Logger.Info($"ApplyOperator - value: {value}");
        // operation.Print();

        switch (operation.Type)
        {
            case OperationType.Digit:
                return Digit(value, operation);

            case OperationType.Octal:
                return ToOctal(value);

            case OperationType.Replace:
                return Replace(value, operation);

            case OperationType.Multiply:
                return Multiply(value, operation);

            case OperationType.Divide:
                return Divide(value, operation);

            case OperationType.BackSpace:
                return BackSpace(value);

            default:
                return value;
        }
    }

    public static int ToOctal(int decimalValue)
    {
        var octal = Convert.ToString((int)decimalValue, 8);
        return int.Parse(octal);
    }

    public static int Replace(int value, Operation operation)
    {
        var oldValue = operation.Operator1?.ToString() ?? "0";
        var newValue = operation.Operator2.ToString();

        var text = value.ToString();
        var replacedText = text.Replace(oldValue, newValue);

        return int.Parse(replacedText);
    }

    public static int Digit(int value, Operation operation)
    {
        if (value == 0)
        {
            return operation.Operator1 ?? 0;
        }

        return (value * 10) + operation.Operator1 ?? 0;
    }

    public static int Multiply(int value, Operation operation)
    {
        if (value == 0)
        {
            return 0;
        }

        return value * operation.Operator1 ?? 0;
    }

    public static int Divide(int value, Operation operation)
    {
        return value / operation.Operator1 ?? 1;
    }

    public static int BackSpace(int value)
    {
        var text = value.ToString();
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        if (text.Length == 1)
        {
            return 0;
        }

        return int.Parse(text[..^1]);
    }
}
