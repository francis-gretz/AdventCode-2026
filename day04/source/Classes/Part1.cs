using NLog;

namespace day04.Classes;

public static class Part1
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static int GetTotalNumberOfRequiredInstructions(Map map)
    {
        var totalNumberOfRequiredInstructions = 0;

        foreach (var barcode in map.Barcodes)
        {
            var numberOfRequiredInstructions = barcode.GetNumberOfRequiredInstructions();

            Logger.Info($"Barcode: {barcode.Instructions} - Number of required instructions: {numberOfRequiredInstructions}");

            totalNumberOfRequiredInstructions += numberOfRequiredInstructions;
        }

        return totalNumberOfRequiredInstructions;
    }
}
F