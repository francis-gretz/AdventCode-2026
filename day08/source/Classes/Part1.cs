using System.Text;
using NLog;

namespace day08.Classes;

public static class Part1
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public static string GetPassword(Map map)
    {
        var minimumLength = map.PasswordStart + map.PasswordLength - 1;

        var length = map.Seed.Length;
        while (length < minimumLength)
        {
            length = map.AddStep();
        }

        return new string([.. map.Text.Skip(map.PasswordStart - 1).Take(map.PasswordLength)]);
    }
}
