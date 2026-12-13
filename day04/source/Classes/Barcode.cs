using NLog;

namespace day04.Classes;

public class Barcode
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public string Instructions { get; set; }

    public char[] Colors { get; } = ['r', 'o', 'y', 'g', 'b', 'v'];

    public Barcode(string instructions)
    {
        Instructions = instructions;
    }

    public int GetNumberOfRequiredInstructions()
    {
        Queue<string> regex = new();

        regex.Enqueue("");

        for (var numberOfBuckets = 6; numberOfBuckets < Instructions.Length; numberOfBuckets++)
        {
            Logger.Info($"numberOfBuckets: '{numberOfBuckets}'");

            if (!CheckBuckets(numberOfBuckets))
            {
                continue;
            }

            return numberOfBuckets;
        }

        return -1;
    }

    private bool CheckBuckets(int numberOfBuckets)
    {
        char[] buckets = new char[numberOfBuckets];
        for (var x = 0; x < numberOfBuckets; x++)
        {
            buckets[x] = '-';
        }

        for (var j = 0; j < Instructions.Length; j++)
        {
            var bucketIndex = j % numberOfBuckets;
            var ch = Instructions[j];

            if (buckets[bucketIndex] == '-')
            {
                buckets[bucketIndex] = ch;
                continue;
            }

            if (ch != '?')
            {
                if (buckets[bucketIndex] == '?')
                {
                    continue;
                }

                if (buckets[bucketIndex] != ch)
                {
                    return false;
                }

                buckets[bucketIndex] = ch;
            }
        }

        return true;
    }
}
