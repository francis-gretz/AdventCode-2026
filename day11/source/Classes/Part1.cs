using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NLog;

namespace day11.Classes;

public static class Part1
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static long GetLocationId(Map map, long initialValue)
    {
        long currentValue = initialValue;

        Logger.Info($"initialValue: {currentValue}");
        foreach (var instruction in map.Instructions)
        {
            currentValue = instruction.GetValue(currentValue);
            Logger.Info($"instruction: {instruction}");
            Logger.Info($"currentValue: {currentValue}");
            Logger.Info($"");
        }

        return currentValue;
    }
}
