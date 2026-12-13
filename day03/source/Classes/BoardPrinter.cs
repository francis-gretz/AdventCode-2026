using System.Text;
using day03.Classes;
using NLog;

public static class BoardPrinter
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static void Print(Map map)
    {
        PrintHeaders(map, false);

        var sb = new StringBuilder();
        for (var y = 0; y <= map.MaxY; y++)
        {
            sb.Clear();
            sb.Append($"{y:0000} -->  ");

            for (var x = 0; x <= map.MaxX; x++)
            {
                sb.Append(GetCharacterFromPosition(map, y, x));
            }

            sb.Append($"  <-- {y:0000}");

            Logger.Info(sb.ToString);
        }

        PrintHeaders(map, true);
    }

    private static void PrintHeaders(Map map, bool isLast)
    {
        var sb1 = new StringBuilder();
        var sb2 = new StringBuilder();
        var sb3 = new StringBuilder();
        var sb4 = new StringBuilder();

        sb1.Append("     -->  ");
        sb2.Append("     -->  ");
        sb3.Append("     -->  ");
        sb4.Append("----------------------");

        for (var i = 1; i <= map.MaxX; i++)
        {
            sb1.Append($"{Digits(i, 0)}");
            sb2.Append($"{Digits(i, 1)}");
            sb3.Append($"{Digits(i, 2)}");
            sb4.Append('-');
        }

        if (map.MaxX >= 100)
        {
            Logger.Info(sb1.ToString() + "  <--");
        }
        if (map.MaxX >= 10)
        {
            Logger.Info(sb2.ToString() + "  <--");
        }

        if (isLast)
        {
            Logger.Info(sb4.ToString());
            Logger.Info(sb3.ToString() + "  <--");
        }
        else
        {
            Logger.Info(sb3.ToString() + "  <--");
            Logger.Info(sb4.ToString());
        }
    }

    private static char GetCharacterFromPosition(Map map, int y, int x)
    {
        var tile = map.Positions.Find(r => r.Y == y && r.X == x);
        return tile is null ? ' ' : '#';
    }

    private static char Digits(int number, int numDigit)
    {
        var s = number.ToString("000");
        var s1 = s[numDigit];

        return numDigit == 2 ? s1
            : s1.Equals('0') ? ' '
            : s1;
    }
}
