using NLog;

namespace day22.Classes;

public record Map()
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public int IndexMovement { get; set; } = 0;

    public List<Secret> Secrets { get; set; } = [];

    public void Print(string text = "", bool printMachines = false)
    {
        Logger.Info("");

        if (!string.IsNullOrWhiteSpace(text))
        {
            Logger.Info($"--- {text} ---");
        }
    }
}