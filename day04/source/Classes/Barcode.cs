namespace day04.Classes;

public class Barcode
{
    public string Instructions { get; set; }

    public char[] Colors { get; } = { 'r', 'o', 'y', 'g', 'b', 'v' };

    private Queue<string> queue = new();
    private List<int> foundIndexes = new();

    public Barcode(string instructions)
    {
        Instructions = instructions;
        foundIndexes = GetAllIndexes();
    }

    public int GetNumberOfRequiredInstructions()
    {
        queue.Enqueue("");
        return GetNumberOfRequiredInstructionsFact();
    }

    public int GetNumberOfRequiredInstructionsFact()
    {
        while (queue.Count > 0)
        {
            var currentInstruction = queue.Dequeue();

            int currentLength = currentInstruction.Length;
            if (currentLength >= Instructions.Length)
            {
                return Instructions.Length;
            }

            if (IsBarcodeProducedByInstructions(currentInstruction))
            {
                return currentLength;
            }

            char nextChar = Instructions[currentLength];
            if (nextChar != '?')
            {
                queue.Enqueue(currentInstruction + nextChar);
                continue;
            }

            foreach (var color in Colors)
            {
                var nextCurrentInstruction = currentInstruction + color;
                queue.Enqueue(nextCurrentInstruction);
            }
        }

        return -1;
    }

    public bool IsBarcodeProducedByInstructions(string currentInstructions)
    {
        var repeatedText = GetRepeatedText(currentInstructions);
        if (Instructions.Length != repeatedText.Length)
        {
            return false;
        }

        if (repeatedText == Instructions)
        {
            return true;
        }

        if (foundIndexes.Count == 0)
        {
            return false;
        }

        var index = 0;
        foreach (var instr in Instructions)
        {
            if (repeatedText[index] != instr && !foundIndexes.Contains(index))
            {
                return false;
            }

            index++;
        }

        return true;
    }

    private string GetRepeatedText(string currentInstructions)
    {
        var numberOfRepeats = GetNumberOfRepeats(currentInstructions);

        return string
            .Concat(RepeatText(currentInstructions, numberOfRepeats)
            .Take(Instructions.Length));
    }

    private int GetNumberOfRepeats(string currentInstructions)
    {
        var lengthCurrent = currentInstructions.Length;
        var lengthInstructions = Instructions.Length;
        if (lengthCurrent == 0 || lengthInstructions == 0)
        {
            return 1;
        }

        return (Instructions.Length / lengthCurrent) + 1;
    }

    public static string RepeatText(string text, int numOfTimes)
    {
        if (numOfTimes <= 0)
        {
            return "";
        }

        return string.Concat(Enumerable.Repeat(text, numOfTimes));
    }

    private List<int> GetAllIndexes()
    {
        var foundIndexes = new List<int>();

        for (int i = 0; i < Instructions.Length; i++)
        {
            if (Instructions[i] == '?')
            {
                foundIndexes.Add(i);
            }
        }

        return foundIndexes;
    }
}
