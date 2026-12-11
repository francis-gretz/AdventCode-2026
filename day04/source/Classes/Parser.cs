namespace day04.Classes;

public static class Parser
{
    public static Map GetMap(string fileName)
    {
        var lines = File
            .ReadAllLines(fileName)
            .ToList();

        var barcodes = lines.Select(line => new Barcode(line)).ToList();

        return new Map(barcodes);
    }
}
