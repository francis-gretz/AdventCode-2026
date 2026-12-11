using day03.Classes;
using FluentAssertions;
using NLog;
using NLog.Targets;
using System.Reflection;

namespace day03_Tests;

public class Part1Tests
{
    [Theory]
    [InlineData("input0.txt", 1)]
    [InlineData("input1.txt", 2)]
    [InlineData("input2.txt", 2)]
    [InlineData("input3.txt", 5)]
    [InlineData("input4.txt", 30)]
    public void GetSquares(string fileName, int expectedSquares)
    {
        InitLog();

        var map = Parser.GetMap(fileName);

        var resultPart1 = Part1.GetSquares(map);

        resultPart1.Should().Be(expectedSquares);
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
