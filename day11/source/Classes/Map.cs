using NLog;

namespace day11.Classes;

public class Map(List<Instruction> instructions)
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public List<Instruction> Instructions = instructions;

    public void Print()
    {
        Logger.Info("");
        Logger.Info("###########");
        Logger.Info("Map");
        Logger.Info("###########");
        Logger.Info("");

        foreach (var instruction in Instructions)
        {
            instruction.Print();
        }
    }
}
