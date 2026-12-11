using NLog;
using NLog.Targets;
using System.Reflection;
using System.Text;

namespace CommonTools;

public static class Tools
{
    public static void Beep(int numberBeeps = 3, bool hasToWait = true)
    {
        for (int i = 0; i < numberBeeps; i++)
        {
            Console.Beep(350, 600); // Frequency: 500 Hz, Duration: 1000 milliseconds (1 second)

            if (hasToWait)
            {
                Thread.Sleep(1000);
            }
        }
    }

    public static void InitLog(string logFileName = "")
    {
        string? projectName = string.IsNullOrWhiteSpace(logFileName)
            ? GetProjectName()
            : logFileName;

        var target = (FileTarget)LogManager.Configuration.FindTargetByName("logFile");
        target.FileName = $"${{basedir}}/../../Logs/{projectName}.log";

        LogManager.ReconfigExistingLoggers();
    }

    public static void PrintHeaders(ILogger logger, int maxX, bool isLast)
    {
        var sb1 = new StringBuilder();
        var sb2 = new StringBuilder();
        var sb3 = new StringBuilder();
        var sb4 = new StringBuilder();

        sb1.Append("     -->  ");
        sb2.Append("     -->  ");
        sb3.Append("     -->  ");
        sb4.Append("----------------------");

        for (var i = 0; i <= maxX; i++)
        {
            sb1.Append($"{Digits(i, 0)}");
            sb2.Append($"{Digits(i, 1)}");
            sb3.Append($"{Digits(i, 2)}");
            sb4.Append('-');
        }

        if (maxX >= 100)
        {
            logger.Info(sb1.ToString() + "  <--");
        }
        if (maxX >= 10)
        {
            logger.Info(sb2.ToString() + "  <--");
        }

        if (isLast)
        {
            logger.Info(sb4.ToString());
            logger.Info(sb3.ToString() + "  <--");
        }
        else
        {
            logger.Info(sb3.ToString() + "  <--");
            logger.Info(sb4.ToString());
        }
    }

    public static char Digits(int number, int numDigit)
    {
        var s = number.ToString("000");
        var s1 = s[numDigit];

        return numDigit == 2
            ? s1
            : s1.Equals('0')
                ? ' '
                : s1;
    }

    private static string? GetProjectName()
    {
        return Assembly.GetCallingAssembly().GetName().Name;
    }
}