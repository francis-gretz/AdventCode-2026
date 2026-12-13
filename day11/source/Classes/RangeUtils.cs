namespace day11.Classes;

public static class RangeUtils
{
    public static List<Range> Merge(Range rangeA, Range rangeB)
    {
        // rangeA equals rangeB
        if (Equals(rangeA, rangeB))
        {
            return [rangeA];
        }

        // rangeA include rangeB
        if (Includes(rangeA, rangeB))
        {
            return [rangeA];
        }

        // rangeB include rangeA
        if (Includes(rangeB, rangeA))
        {
            return [rangeB];
        }

        // rangeA overlapes rangeB
        if (Overlapes(rangeA, rangeB))
        {
            var range = new Range(rangeA.Min, rangeB.Max);
            return [range];
        }

        // rangeB overlapes rangeA
        if (Overlapes(rangeB, rangeA))
        {
            var range = new Range(rangeB.Min, rangeA.Max);
            return [range];
        }

        return [rangeA, rangeB];
    }

    public static List<Range> SubstractRange(Range rangeA, Range rangeB)
    {
        // rangeA equals rangeB
        if (Equals(rangeA, rangeB))
        {
            return [];
        }

        // rangeA overlapes rangeB
        if (Overlapes(rangeA, rangeB))
        {
            var range = new Range(rangeA.Min, rangeB.Min);
            return [range];
        }

        // rangeB overlapes rangeA
        if (Overlapes(rangeB, rangeA))
        {
            var range = new Range(rangeB.Max, rangeA.Max);
            return [range];
        }

        // rangeA include rangeB
        if (Includes(rangeA, rangeB))
        {
            if (StartsWith(rangeA, rangeB))
            {
                var range = new Range(rangeB.Max, rangeA.Max);
                return [range];
            }

            if (EndsWith(rangeA, rangeB))
            {
                var range = new Range(rangeA.Min, rangeA.Min);
                return [range];
            }

            var rangeX = new Range(rangeA.Min, rangeB.Min);
            var rangeY = new Range(rangeB.Max, rangeA.Max);
            return [rangeX, rangeY];
        }

        // rangeB include rangeA
        if (Includes(rangeB, rangeA))
        {
            return [];
        }

        return [];
    }

    private static bool Includes(Range rangeA, Range rangeB)
    {
        return rangeA.Min <= rangeB.Min && rangeB.Max <= rangeA.Max;
    }

    private static bool Overlapes(Range rangeA, Range rangeB)
    {
        return rangeA.Min <= rangeB.Max && rangeB.Min <= rangeA.Max;
    }

    private static bool Equals(Range rangeA, Range rangeB)
    {
        return StartsWith(rangeA, rangeB) && EndsWith(rangeA, rangeB);
    }

    private static bool StartsWith(Range rangeA, Range rangeB)
    {
        return rangeA.Min == rangeB.Min;
    }

    private static bool EndsWith(Range rangeA, Range rangeB)
    {
        return rangeA.Max == rangeB.Max;
    }
}
