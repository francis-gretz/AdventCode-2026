namespace day11.Classes;

public static class Parser
{
    public static Map GetMap(string fileName)
    {
        var instructions = new List<Instruction>();

        foreach (var lineText in File.ReadAllLines(fileName))
        {
            var line = lineText.Replace("acc = ", "");

            var parts = line.Split("if");
            var condition = ParseCondition(parts);
            var instruction = ParseInstruction(parts[0].Trim(), condition);

            instructions.Add(instruction);
        }

        return new Map(instructions);
    }

    private static Instruction ParseInstruction(string instructionPart, Condition? condition)
    {
        if (instructionPart.StartsWith("acc + "))
        {
            var text = instructionPart.Replace("acc + ", "").Trim();
            var number = long.Parse(text);
            return new Instruction(Operation.Add, number, condition, true);
        }
        else
        {
            var text = instructionPart.Split(" - ");
            var number = long.Parse(text[0].Trim());
            return new Instruction(Operation.Substract, number, condition, false);
        }
    }

    private static Condition? ParseCondition(string[] parts)
    {
        if (parts.Length != 2)
        {
            return null;
        }
        var conditionPart = parts[1].Trim();
        if (string.IsNullOrWhiteSpace(conditionPart))
        {
            return null;
        }

        if (conditionPart.Contains('<', StringComparison.CurrentCulture))
        {
            return NewContion(conditionPart, '<', Comparation.Less);
        }

        return NewContion(conditionPart, '>', Comparation.Greater);
    }

    private static Condition NewContion(string conditionPart, char symbol, Comparation comparation)
    {
        var numberPart = conditionPart.Split(symbol)[1];
        var number = long.Parse(numberPart);

        return new Condition(comparation, number);
    }
}
