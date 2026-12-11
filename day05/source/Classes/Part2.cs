// using NLog;

// namespace day05.Classes;

// public static class Part2
// {
//     private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

//     public static int GetTotalNumberOfRequiredInstructions(Map map)
//     {
//         var barcodeUnique = string.Concat(map.Barcodes);

//         var barcode = new Barcode(barcodeUnique);

//         var totalNumberOfRequiredInstructions = barcode.GetNumberOfRequiredInstructions();

//         Logger.Info($"Barcode: {barcode.Instructions} - Number of required instructions: {totalNumberOfRequiredInstructions}");

//         return totalNumberOfRequiredInstructions;
//     }
// }
