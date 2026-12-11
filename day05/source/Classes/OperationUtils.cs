using NLog;

namespace day05.Classes;

public static class OperationUtils
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static nuint ApplyOperator(nuint value, Operation operation)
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

    public static nuint ToOctal(nuint decimalValue)
    {
        var octal = Convert.ToString((int)decimalValue, 8);
        return nuint.Parse(octal);
    }

    public static nuint Replace(nuint value, Operation operation)
    {
        var oldValue = operation.Operator1?.ToString() ?? "0";
        var newValue = operation.Operator2.ToString();

        var text = value.ToString();
        var replacedText = text.Replace(oldValue, newValue);

        return nuint.Parse(replacedText);
    }

    public static nuint Digit(nuint value, Operation operation)
    {
        if (value == 0)
        {
            return operation.Operator1 ?? 0;
        }

        return (value * 10) + operation.Operator1 ?? 0;
    }

    public static nuint Multiply(nuint value, Operation operation)
    {
        if (value == 0)
        {
            return 0;
        }

        return value * operation.Operator1 ?? 0;
    }

    public static nuint Divide(nuint value, Operation operation)
    {
        return value / operation.Operator1 ?? 1;
    }

    public static nuint BackSpace(nuint value)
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

        return nuint.Parse(text[..^1]);
    }
}
