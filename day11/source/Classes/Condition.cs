namespace day11.Classes;

public class Condition(Comparation comparation, long comparationValue)
{
    public Comparation Comparation { get; } = comparation;

    public long ComparationValue { get; } = comparationValue;

    public bool IsConditionTrue(long currentValue)
    {
        if (Comparation == Comparation.Greater)
        {
            return currentValue > ComparationValue;
        }

        return currentValue < ComparationValue;
    }

    public override string ToString()
    {
        if (Comparation == Comparation.Greater)
        {
            return $"if acc > {ComparationValue}";
        }

        return $"if acc < {ComparationValue}";
    }
}
