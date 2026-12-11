using day07.Classes;
using FluentAssertions;
using NLog;
using NLog.Targets;
using System.Reflection;

namespace day07_Tests;

public class PositionHelpersTests
{
    [Theory]
    [InlineData(11, 22, 33, 44, 44, 66)]
    [InlineData(12, 23, 34, 56, 46, 79)]
    [InlineData(10, 20, 1, 2, 11, 22)]
    [InlineData(10, 20, -1, -2, 9, 18)]
    [InlineData(10, 20, -1, 3, 9, 23)]
    [InlineData(10, 20, 5, -4, 15, 16)]
    public void GetFrom(int posX, int posY, int deltaX, int deltaY, int expectedX, int expectedY)
    {
        var pos = new Position(posX, posY);
        var delta = new Position(deltaX, deltaY);

        var from = PositionHelpers.GetFrom(pos, delta);

        from.Should().Be(new Position(expectedX, expectedY));
    }

    [Theory]
    [InlineData(11, 22, 33, 44, -22, -22)]
    [InlineData(11, 22, 11, 22, 0, 0)]
    [InlineData(10, 20, 11, 22, -1, -2)]
    [InlineData(55, 66, 24, 34, 31, 32)]
    public void GetFromReverse(int posX, int posY, int deltaX, int deltaY, int expectedX, int expectedY)
    {
        var pos = new Position(posX, posY);
        var delta = new Position(deltaX, deltaY);

        var fromReverse = PositionHelpers.GetFromReverse(pos, delta);

        fromReverse.Should().Be(new Position(expectedX, expectedY));
    }

    [Theory]
    [InlineData(11, 22, 33, 44, 22, 33)]
    [InlineData(11, 22, 11, 22, 11, 22)]
    [InlineData(10, 20, 11, 22, 10, 21)]
    [InlineData(55, 66, 24, 34, 39, 50)]
    public void GetBetween(int posaX, int posaY, int posbX, int posbY, int expectedX, int expectedY)
    {
        var posA = new Position(posaX, posaY);
        var posB = new Position(posbX, posbY);

        var between = PositionHelpers.GetBetween(posA, posB);

        between.Should().Be(new Position(expectedX, expectedY));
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
