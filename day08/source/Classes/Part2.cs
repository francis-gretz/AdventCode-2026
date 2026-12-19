using System.Text;
using NLog;

namespace day08.Classes;

public static class Part2
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static long TriangleNumber(long n)
    {
        if (n < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "n must be non-negative.");
        }

        return n * (n + 1) / 2;
    }

    public static string GetPassword(Map map)
    {
        map.PasswordStart += 100_000_000_000_000;

        // # Let i, starting 0, be the element you want
        // # Therefore, for some N, seed + N(N-1)/2 <= i < seed + N(N+1)/2
        // # N = floor((1 + sqrt(1 + 8(i - seed))) / 2)
        // # Let j, starting 0, be the jth element of the Nth group
        // # Thus, j = i - seed - N(N-1)/2
        // # We also know that j was the string[2N - 2 - j]
        // # Therefore, we can recursively set (2N - 2 - j) as are new i

        var sb = new StringBuilder();

        long seedLen = map.Seed.Length;
        long start = map.PasswordStart - 1;
        long end = map.PasswordStart + map.PasswordLength - 1;

        for (var index = start; index < end; index++)
        {
            long i = index;

            while (i >= seedLen) // The i is too high to index from the seed
            {
                var m = i - seedLen;

                double nDouble = Math.Floor((1.0 + Math.Sqrt(1.0 + 8.0 * m)) / 2.0);
                long n = (long)nDouble;

                var j = m - n * (n - 1) / 2;
                i = 2 * n - 2 - j;
            }

            sb.Append(map.Seed[(int)i]);
        }

        return sb.ToString();
    }
}
