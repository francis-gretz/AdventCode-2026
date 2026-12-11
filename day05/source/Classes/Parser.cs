namespace day05.Classes;

public static class Parser
{
    public static Map GetMap(string fileName)
    {
        var lines = File
            .ReadAllText(fileName)
            .Split(" ");

        List<Operation> operations = [];
        foreach (var line in lines)
        {
            var strippedLine = line.Replace("[", "").Replace("]", "");
            if (strippedLine == "oct")
            {
                operations.Add(new Operation(OperationType.Octal, null, null));
                continue;
            }

            if (strippedLine == "bksp")
            {
                operations.Add(new Operation(OperationType.BackSpace, null, null));
                continue;
            }

            if (strippedLine.Contains('*'))
            {
                var operatorM1 = nuint.Parse(strippedLine.Replace("*", ""));
                operations.Add(new Operation(OperationType.Multiply, operatorM1, null));
                continue;
            }

            if (strippedLine.Contains('/'))
            {
                var operatorD1 = nuint.Parse(strippedLine.Replace("/", ""));
                operations.Add(new Operation(OperationType.Divide, operatorD1, null));
                continue;
            }

            if (strippedLine.Contains("->"))
            {
                var operators = strippedLine.Split("->");
                var operatorR1 = nuint.Parse(operators[0]);
                var operatorR2 = nuint.Parse(operators[1]);
                operations.Add(new Operation(OperationType.Replace, operatorR1, operatorR2));
                continue;
            }

            var operatorG1 = nuint.Parse(strippedLine);
            operations.Add(new Operation(OperationType.Digit, operatorG1, null));
        }

        return new Map(operations);
    }
}
