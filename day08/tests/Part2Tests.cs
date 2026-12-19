using System.Reflection;
using day08.Classes;
using FluentAssertions;
using NLog;
using NLog.Targets;

namespace day08_Tests;

public class Part2Tests
{
    //1, 3, 6, 10, 15, 21,
    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 3)]
    [InlineData(3, 6)]
    [InlineData(4, 10)]
    [InlineData(5, 15)]
    [InlineData(6, 21)]
    public void TriangleNumber(long number, long expectedResult)
    {
        var result = Part2.TriangleNumber(number);

        result.Should().Be(expectedResult);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(20)]
    [InlineData(33)]
    public void LengthAfterKStep(int step)
    {
        var seed = "abcde";
        var passwordStart = 10;
        var passwordLength = 10;

        var expectedLength = seed.Length + (int)Part2.TriangleNumber(step);

        var map = new Map(seed, passwordStart, passwordLength);

        int result = seed.Length;
        for (var n = 1; n <= step; n++)
        {
            result = map.AddStep();
        }

        result.Should().Be(expectedLength);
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
