namespace day22.Classes;

public class Part1(Map map)
{
    private readonly Map map = map;

    public long TwoThousand()
    {
        long result = 0;
        foreach (var secret in map.Secrets)
        {
            for (var i = 0; i < 2000; i++)
            {
                GetNextSecret(secret);
            }

            result += secret.InitialValue;
        }

        return result;
    }

    public void GetNextSecret(Secret secret)
    {
        var pass1 = Pass1(secret);
        secret.InitialValue = pass1;

        var pass2 = Pass2(secret);
        secret.InitialValue = pass2;

        var pass3 = Pass3(secret);
        secret.InitialValue = pass3;
    }

    //Calculate the result of multiplying the secret number by 64. Then, mix this result into the secret number. Finally, prune the secret number.
    public long Pass1(Secret secret)
    {
        var temp1 = secret.InitialValue * 64;

        var temp2 = Mix(temp1, secret.InitialValue);

        var temp3 = Prune(temp2);

        return temp3;
    }

    //Calculate the result of dividing the secret number by 32. Round the result down to the nearest integer.Then, mix this result into the secret number.Finally, prune the secret number.
    public long Pass2(Secret secret)
    {
        var temp1 = secret.InitialValue / 32;

        var temp2 = Mix(temp1, secret.InitialValue);

        var temp3 = Prune(temp2);

        return temp3;
    }

    //Calculate the result of multiplying the secret number by 2048. Then, mix this result into the secret number.Finally, prune the secret number.
    public long Pass3(Secret secret)
    {
        var temp1 = secret.InitialValue * 2048;

        var temp2 = Mix(temp1, secret.InitialValue);

        var temp3 = Prune(temp2);

        return temp3;
    }

    //To mix a value into the secret number, calculate the bitwise XOR of the given value and the secret number.Then, the secret number becomes the result of that operation. (If the secret number is 42 and you were to mix 15 into the secret number, the secret number would become 37.)
    public long Mix(long valueA, long valueB)
    {
        //uint a = 0b_1111_1000;
        //uint b = 0b_0001_1100;
        var c = valueA ^ valueB;
        //Console.WriteLine(Convert.ToString(valueA, toBase: 2));
        //Console.WriteLine(Convert.ToString(valueB, toBase: 2));
        //Console.WriteLine(Convert.ToString(c, toBase: 2));
        return c;
        // Output:
        // 11100100
    }

    //To prune the secret number, calculate the value of the secret number modulo 16777216. Then, the secret number becomes the result of that operation. (If the secret number is 100000000 and you were to prune the secret number, the secret number would become 16113920.)
    public long Prune(long value)
    {
        //If the secret number is 100000000 and you were to prune the secret number, the secret number would become 16113920.)

        //uint a = 0b_1111_1000;
        //uint b = 0b_0001_1100;
        var c = value % 16777216;
        return c;
        // Output:
        // 11100100
    }
}