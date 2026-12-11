using System.ComponentModel.DataAnnotations;
using System.Text;
using NLog;

namespace day08.Classes;

public class Map
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public string Seed { get; }

    public int PasswordStart { get; }

    public int PasswordLength { get; }

    public int Step { get; set; }

    // private StringBuilder sb;

    public string Text { get; set; }

    public Map(string seed, int passwordStart, int passwordLength)
    {
        Seed = seed;
        PasswordStart = passwordStart;
        PasswordLength = passwordLength;

        // sb = new StringBuilder();
        Text = seed;
        Step = 1;
    }

    public int AddStep()
    {
        // Step 1:
        // abcde
        // ^    v
        // abcdea
        // var ditchBefore = string.Concat(Enumerable.Repeat(" ", Step - 1)
        //     .Concat(Enumerable.Repeat("^", Step)));

        // var ditchAfter = string.Concat(Enumerable.Repeat(" ", Text.Length)
        //     .Concat(Enumerable.Repeat("v", Step)));

        var ditchBefore = new string(' ', Step - 1) + new string('^', Step);
        var ditchAfter = new string(' ', Text.Length) + new string('v', Step);

        Logger.Info($"Step {Step}:");
        Logger.Info($"{ditchBefore}");
        Logger.Info($"{ditchAfter}");

        var textToCopy = new string([.. Text
            .Skip(Step - 1)
            .Take(Step)
            .Reverse()]);

        Text += textToCopy;
        Step++;
        Logger.Info($"{Text}");

        return Text.Length;
    }

    public void Print()
    {
        Logger.Info($"Seed: {Seed}");
        Logger.Info($"Password start: {PasswordStart}");
        Logger.Info($"Password length: {PasswordLength}");
    }
}
