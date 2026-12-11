using day02.Classes;
using FluentAssertions;
using NLog;
using NLog.Targets;
using System.Reflection;

namespace day02_Tests;

public class RangeTests
{
    [Theory]
    [InlineData(11, 22, 33)]
    [InlineData(99, 115, 99)]
    [InlineData(998, 1012, 1010)]
    [InlineData(1188511880, 1188511890, 1188511885)]
    [InlineData(222220, 222224, 222222)]
    [InlineData(1698522, 1698528, 0)]
    [InlineData(446443, 446449, 446446)]
    [InlineData(38593856, 38593862, 38593859)]
    public void GetStartTypeFromFileInput0(long min, long max, long expected)
    {
        var range = new RangeIds(min, max);

        var invalidIds = range.GetInvalidIds(Part1.IsInvalidId);

        invalidIds.Should().Be(expected);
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
