using System.Text;
using NLog;

namespace day06.Classes;

public class Layout
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public int Side { get; set; }

    public int N { get; set; }

    public int[] X { get; set; } = [];

    public int[] Y { get; set; } = [];

    public void Print()
    {
        Logger.Info("");
        Logger.Info("###########");
        Logger.Info("Layout");
        Logger.Info("###########");
        Logger.Info("");

        var sb = new StringBuilder();
        for (var i = 0; i <= N; i++)
        {
            sb.Clear();
            for (var j = 0; j <= N; j++)
            {
                for (var h = 0; h <= N; h++)
                {
                    if (X[h] == i && Y[h] == j)
                    {
                        sb.Append($"{h} - ");
                        break;
                    }
                }
            }

            Logger.Info(sb.ToString());
        }

        Logger.Info("");
    }

    public Position Transform(int t, int y, int x)
    {
        var result = new Position(y, x);

        if ((t & 1) != 0)
        {
            result.X = this.Side - 1 - result.X;
        }

        if ((t & 2) != 0)
        {
            result.Y = this.Side - 1 - result.Y;
        }

        if ((t & 4) != 0)
        {
            // swap
            result.Swap();
        }

        return result;
    }

    public bool Fits(int t, List<Rule> rules)
    {
        var r0 = rules.First();
        var p0 = this.Transform(t, this.Y[r0.Key], this.X[r0.Key]);

        foreach (var r in rules.Skip(1))
        {
            var p = this.Transform(t, this.Y[r.Key], this.X[r.Key]);
            if (
                p.X - p0.X != r.Position.X - r0.Position.X
                || p.Y - p0.Y != r.Position.Y - r0.Position.Y
            )
            {
                return false;
            }
        }

        return true;
    }
}
