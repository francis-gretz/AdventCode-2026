using day07.Classes;
using FluentAssertions;
using NLog;
using NLog.Targets;
using System.Reflection;

namespace day07_Tests;

public class InstructionUtilsTests
{
    [Fact]
    public void GetFrom()
    {
        var instructionA = new InstructionAt("nodeA", new Position(11, 22));
        var nodeA = new Node("nodeA");

        var map = new Map([nodeA], [instructionA]);

        var from = InstructionUtils.GetFrom(map, "nodeA", new Position(77, 99), []);

        from.Should().Be(new Position(88, 121));
    }

    [Fact]
    public void GetBetween()
    {
        var instructionA = new InstructionAt("nodeA", new Position(11, 22));
        var nodeA = new Node("nodeA");

        var instructionB = new InstructionAt("nodeB", new Position(66, 88));
        var nodeB = new Node("nodeB");

        var map = new Map([nodeA, nodeB], [instructionA, instructionB]);

        var from = InstructionUtils.GetBetween(map, "nodeA", "nodeB");

        from.Should().Be(new Position(38, 55));
    }

    [Fact]
    public void GetReverseFrom()
    {
        var instructionA = new InstructionAt("nodeA", new Position(11, 22));
        var instructionB = new InstructionFrom("nodeA", "nodeB", new Position(+66, +88));

        var nodeA = new Node("nodeA");

        var map = new Map([nodeA], [instructionA, instructionB]);

        var from = InstructionUtils.GetFrom(map, "nodeA", new Position(44, 55), []);

        from.Should().Be(new Position(38, 55));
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
