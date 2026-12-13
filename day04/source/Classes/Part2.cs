using NLog;

namespace day04.Classes;

public static class Part2
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static int GetTotalNumberOfRequiredInstructions(Map map)
    {
        var barcodeUnique = string.Concat(map.Barcodes.Select(x => x.Instructions));

        var barcode = new Barcode(barcodeUnique);

        Logger.Info($"Barcode: length: {barcodeUnique.Length}");

        var totalNumberOfRequiredInstructions = barcode.GetNumberOfRequiredInstructions();

        Logger.Info($"Barcode instructions: '{barcode.Instructions}'");
        Logger.Info($"Number of required instructions: {totalNumberOfRequiredInstructions}");

        return totalNumberOfRequiredInstructions;
    }
}
