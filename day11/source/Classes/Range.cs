using NLog;

namespace day11.Classes;

public class Range(long min, long max)
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public long Min { get; } = min;
    public long Max { get; } = max;

    public void Print()
    {
        Logger.Info($"Min: {Min} -> Max: {Max}");
    }

    public bool Equals(Range other)
    {
        return Min == other.Min && Max == other.Max;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Min, Max);
    }

    public override bool Equals(object obj)
    {
        return obj is Range other && Min == other.Min && Max == other.Max;
    }

    public static bool operator ==(Range x, Range y)
    {
        return x.Equals(y);
    }

    public static bool operator !=(Range x, Range y)
    {
        return !(x == y);
    }
}
