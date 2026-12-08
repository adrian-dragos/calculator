namespace Calculator;

using System.Text;

internal class InputWriter
{
    private readonly Stack<char> roundBrakets = new();

    public string Write()
    {
        StringBuilder input = new();

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                break;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                PerformBackspace(input);
                continue;
            }

            WriteIfAllowed(input, key.KeyChar);
        }

        string result = input.ToString();
        return result;
    }

    private static void PerformBackspace(StringBuilder input)
    {
        if (input.Length <= 0)
        {
            return;
        }

        input.Length--;
        Console.Write("\b \b");
    }

    private void WriteIfAllowed(StringBuilder input, char c)
    {
        if (c.Equals('('))
        {
            roundBrakets.Push('(');
            input.Append(c);
            Console.Write(c);
            return;
        }

        if (c.Equals(')') && roundBrakets.Count > 0)
        {
            roundBrakets.Pop();
            input.Append(c);
            Console.Write(c);
            return;
        }


        if (char.IsDigit(c) || "+-*/()".Contains(c))
        {
            input.Append(c);
            Console.Write(c);
        }
    }
}
