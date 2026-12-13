using System.Reflection;
using day11.Classes;
using FluentAssertions;
using NLog;
using NLog.Targets;

namespace day11_Tests;

public class RangeUtilsTests
{
    [Theory]
    [InlineData(1, 20, 2, 20, 1, 20)]
    [InlineData(1, 20, 2, 25, 1, 25)]
    [InlineData(5, 20, 2, 37, 2, 37)]
    public void MergeInOne(
        long minA,
        long maxA,
        long minB,
        long maxB,
        long expectedMin,
        long expectedMax
    )
    {
        var rangeA = new day11.Classes.Range(minA, maxA);
        var rangeB = new day11.Classes.Range(minB, maxB);

        var result = RangeUtils.Merge(rangeA, rangeB);

        result.Should().Equal([new day11.Classes.Range(expectedMin, expectedMax)]);
    }

    [Theory]
    [InlineData(1, 20, 40, 50)]
    [InlineData(40, 50, 10, 20)]
    [InlineData(5, 20, 37, 37)]
    public void MergeInTwo(long minA, long maxA, long minB, long maxB)
    {
        var rangeA = new day11.Classes.Range(minA, maxA);
        var rangeB = new day11.Classes.Range(minB, maxB);

        var result = RangeUtils.Merge(rangeA, rangeB);

        result.Should().Equal([rangeA, rangeB]);
    }

    private static string? GetProjectName()
    {
        return Assembly.GetCallingAssembly().GetName().Name;
    }

    private static void InitLog()
    {
        string? projectName = GetProjectName();

        var target = (FileTarget)LogManager.Configuration.FindTargetByName("logFile");
        target.FileName = $"${{basedir}}/../../Logs/{projectName}.log";

        LogManager.ReconfigExistingLoggers();
    }
}
