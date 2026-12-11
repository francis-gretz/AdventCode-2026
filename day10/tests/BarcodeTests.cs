using day10.Classes;
using FluentAssertions;
using NLog;
using NLog.Targets;
using System.Reflection;

namespace day10_Tests;

public class BarcodeTests
{
    [Theory]
    [InlineData("??b?????", "bbbbbbbb", true)]
    [InlineData("o??v???y", "ovyvoovy", true)]
    public void IsBarcodeProducedByInstructions(string instructions, string currentInstructions, bool expectedResult)
    {
        var barcode = new Barcode(instructions);

        var result = barcode.IsBarcodeProducedByInstructions(currentInstructions);

        result.Should().Be(expectedResult);
    }

    [Theory]
    [InlineData("rgbrgbrgbr", 3)]
    [InlineData("?rv", 2)]
    [InlineData("o??v???y", 5)]
    public void GetNumberOfRequiredInstructions(string instructions, int expectedCount)
    {
        var barcode = new Barcode(instructions);

        var result = barcode.GetNumberOfRequiredInstructions();

        result.Should().Be(expectedCount);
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
