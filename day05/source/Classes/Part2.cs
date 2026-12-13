using NLog;

namespace day05.Classes;

public static class Part2
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static int GetSumReachables(Map map)
    {
        var computedValues = new HashSet<int> { 0 };

        while (true)
        {
            var nextValues = new HashSet<int>(computedValues);

            foreach (var screen in computedValues)
            {
                foreach (var result in ApplyOperation(screen, map.Operations))
                {
                    nextValues.Add(result);
                }
            }

            if (nextValues.Count == computedValues.Count)
            {
                break;
            }

            computedValues = nextValues;
        }

        return computedValues.Sum();
    }

    private static IEnumerable<int> ApplyOperation(int currentValue, List<Operation> operations)
    {
        foreach (var operation in operations)
        {
            var result = OperationUtils.ApplyOperation(currentValue, operation);

            if (result < 10000)
            {
                yield return result;
            }
        }
    }
}
