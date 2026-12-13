using NLog;

namespace day11.Classes;

public static class Part2
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static long GetHowManyLocationIdsProduceNumber(Map map, long initialValue)
    {
        Queue<long> queue = new();
        queue.Enqueue(initialValue);

        var reversedInstructions = map.Instructions.AsEnumerable().Reverse().ToList();

        ProcessInstruction(reversedInstructions, queue);

        var result = queue.ToHashSet().Count;

        return result;
    }

    private static void ProcessInstruction(
        List<Instruction> reversedInstructions,
        Queue<long> queue
    )
    {
        Queue<long> instructionQueue = new();

        while (queue.Count > 0)
        {
            var currentValue = queue.Dequeue();

            foreach (var instruction in reversedInstructions)
            {
                var nextValue = instruction.GetValue(currentValue);

                instructionQueue.Enqueue(nextValue);

                Logger.Info($"instruction: {instruction}");
                Logger.Info($"currentValue: {nextValue}");
                Logger.Info($"");
            }
        }

        queue = instructionQueue;
    }
}


// 2026 + 359 = 2385

// if (acc >= 2385)
//   acc
// else
//   4769..2385