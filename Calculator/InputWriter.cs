namespace Calculator;

using System.Text;

internal class InputWriter
{
    private static string AllowedOperations = "+-/*";
    private readonly Stack<char> RoundBrakets = new();
    private (short prev, short curr) State = (0, 0);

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

            //if (key.Key == ConsoleKey.Backspace)
            //{
            //    PerformBackspace(input);
            //    continue;
            //}

            WriteIfAllowed(input, key.KeyChar);
        }

        string result = input.ToString();
        
        return result;
    }

    private void PerformBackspace(StringBuilder input)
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
        if (State.curr == 0)
        {
            if (char.IsDigit(c))
            {
                State = (State.curr, 1);
            }
            else if (c == '(')
            {
                State = (State.curr, 4);
                RoundBrakets.Push('(');
            }
            else if (c == '-')
            {
                State = (State.curr, 1);
            }

            if (State.curr != 0)
            {
                input.Append(c);
                Console.Write(c);
            }

            return;
        }

        if (State.curr == 1)
        {
            if (char.IsDigit(c))
            {
                input.Append(c);
                Console.Write(c);
            }
            else if (AllowedOperations.Contains(c))
            {
                input.Append(c);
                Console.Write(c);
            }
            else if (c == ')' && RoundBrakets.TryPop(out char r))
            {
                State = (State.curr, 2);

                input.Append(c);
                Console.Write(c);
            }
            else if (c == '(')
            {
                input.Append('*');
                Console.Write('*');
                RoundBrakets.Push('(');

                input.Append(c);
                Console.Write(c);
            }

            return;
        }

        if (State.curr == 2)
        {
            if (c == '(')
            {
                input.Append(c);
                RoundBrakets.Push('(');
                Console.Write(c);
            }
            else if (AllowedOperations.Contains(c))
            {
                State = (State.curr, 1);

                input.Append(c);
                Console.Write(c);
            }
            else if (char.IsDigit(c))
            {
                State = (State.curr, 1);

                input.Append('*');
                Console.Write('*');

                input.Append(c);
                Console.Write(c);
            }
        }

    }
}
