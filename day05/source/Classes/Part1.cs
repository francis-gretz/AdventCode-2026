using System.Text;
using NLog;

namespace day05.Classes;

public static class Part1
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static int GetSumReachables(Map map)
    {
        HashSet<int> numberReachables = [];

        foreach (var operation1 in map.Operations)
        // foreach (var operation1 in map.Operations.Where(op => op.Type == OperationType.Digit))
        {
            Logger.Info($"----------------");

            // var value1 = operation1?.Operator1 ?? 0;
            var value1 = OperationUtils.ApplyOperator(0, operation1);
            numberReachables.Add(value1);

            foreach (var operation2 in map.Operations)
            {
                var value2 = OperationUtils.ApplyOperator(value1, operation2);
                numberReachables.Add(value2);

                foreach (var operation3 in map.Operations)
                {
                    Logger.Info($"----------------");

                    var value3 = OperationUtils.ApplyOperator(value2, operation3);
                    Logger.Info($"   - {operation1} = {value1}");
                    Logger.Info($"   - {operation2} = {value2}");
                    Logger.Info($"   - {operation3} - {value3}");

                    numberReachables.Add(value3);
                }
            }
        }

        var sb = new StringBuilder();
        int sum = 0;
        foreach (var item in numberReachables)
        {
            sb.Append(item.ToString() + " ");
            sum += item;
        }

        Logger.Info($"numberReachables - {sb}: {sum}");

        return sum;
    }
}
