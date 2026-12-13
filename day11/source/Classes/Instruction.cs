using System.Text;
using NLog;

namespace day11.Classes;

public class Instruction(Operation operation, long number, Condition? condition, bool isFirstAcc)
{
    private static readonly ILogger Logger = LogManager.GetCurrentClassLogger();

    public Operation Operation { get; } = operation;

    public long Number { get; } = number;

    public Condition? Condition { get; } = condition;

    public bool IsFirstAcc { get; } = isFirstAcc;

    public override string ToString()
    {
        var sb = new StringBuilder();

        sb.Append($"acc = ");
        if (Operation == Operation.Add)
        {
            if (IsFirstAcc)
            {
                sb.Append($"acc + {Number}");
            }
            else
            {
                sb.Append($"{Number} + acc");
            }
        }
        else
        {
            if (IsFirstAcc)
            {
                sb.Append($"acc - {Number}");
            }
            else
            {
                sb.Append($"{Number} - acc");
            }
        }

        if (Condition != null)
        {
            sb.Append($" {Condition}");
        }

        return sb.ToString();
    }

    public void Print()
    {
        Logger.Info($"{this}");
    }

    public long GetValue(long currentValue)
    {
        if (Condition != null)
        {
            if (!Condition.IsConditionTrue(currentValue))
            {
                return currentValue;
            }
        }

        if (Operation == Operation.Add)
        {
            return currentValue + Number;
        }

        if (IsFirstAcc)
        {
            return currentValue - Number;
        }

        return Number - currentValue;
    }

    public List<Range> GetReverseValues(long currentValue)
    {
        return [];

        /*
                if (Condition != null)
                {
                    if (!Condition.IsConditionTrue(currentValue))
                    {
                        return currentValue;
                    }
                }
        
                if (Operation == Operation.Add)
                {
                    var reverse = currentValue - Number;
                    new
                }
        
                if (IsFirstAcc)
                {
                    return currentValue - Number;
                }
        
                return Number - currentValue;
                */
    }
}
