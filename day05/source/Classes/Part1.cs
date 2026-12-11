using System.Text;
using NLog;

namespace day05.Classes;

public static class Part1
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static nuint GetSumReachables(Map map)
    {
        HashSet<nuint> numberReachables = [];

        foreach (var operation1 in map.Operations.Where(op => op.Type == OperationType.Digit))
        {
            Logger.Info($"----------------");

            nuint value1 = operation1?.Operator1 ?? 0;

            foreach (var operation2 in map.Operations)
            {
                var value2 = OperationUtils.ApplyOperator(value1, operation2);

                foreach (var operation3 in map.Operations)
                {
                    var value3 = OperationUtils.ApplyOperator(value2, operation3);
                    Logger.Info($"2 - {operation1} - {value1} - {operation2} - {value2} - {operation3} - {value3}");

                    numberReachables.Add(value3);
                }
            }
        }

        nuint sum = 0;
        foreach (var item in numberReachables)
        {
            sum += item;
        }

        var sb = new StringBuilder();
        foreach (var number in numberReachables)
        {
            sb.Append(number.ToString() + " ");
        }
        Logger.Info($"numberReachables - {sb}: {sum}");

        return sum;
    }
}