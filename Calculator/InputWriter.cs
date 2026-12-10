namespace Calculator;

using System.Text;

internal class InputWriter
{
    private readonly Stack<char> _roundBrackets = new();

    private short _state = 0;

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

            WriteIfAllowed(input, key.KeyChar);
        }

        string result = input.ToString();

        return result;
    }

    private void WriteIfAllowed(StringBuilder input, char c)
    {
        if (_state == 0)
        {
            if (c == '0')
            {
                _state = 5;
            }
            else if (c >= '1' && c <= '9')
            {
                _state = 1;
            }
            else if (c >= '-')
            {
                _state = 6;
            }
            else if (c == '(')
            {
                _state = 4;
            }
            else
            {
                return;
            }
            Write(input, c);
        }

        if (_state == 1)
        {
            if (c >= '0' && c <= '9')
            {
                _state = 1;
            }
            else if ("+-/*".Contains(c))
            {
                _state = 1;
            }
            else if (c == '(')
            {
                _state = 4;
            }
            else if (c == ')' && _roundBrackets.Count() > 0)
            {
               
                _state = 3;
            }
            else
            {
                return;
            }
            Write(input, c);
        }

        if (_state == 2)
        {
            if ("+-/*".Contains(c))
            {
                _state = 2;
                Backspace(input);
            }
            else if (c >= '1' && c <= '9')
            {
                _state = 1;
            }
            else if (c == '0')
            {
                _state = 5;
            }
            else
            {
                return;
            }
            Write(input, c);
        }

        if (_state == 4)
        {
            if (c == '(')
            {
                _state = 4;
            }
            else if (c == '0')
            {
                _state = 5;
            }
            else if (c >= '1' && c <= '9')
            {
                _state = 1;
            }
            else
            {
                return;
            }
            Write(input, c);
        }

        if (_state == 5)
        {
            if (c == '0')
            {
                _state = 5;
                Backspace(input);
            }
            else if (c >= '1' && c <= '9')
            {
                _state = 1;
            }
            else if ("+-/*".Contains(c))
            {
                _state = 2;
            }
            else if (c == '(')
            {
                _state = 4;
            }
            else
            {
                return;
            }

            Write(input, c);
        }

        if (_state == 6)
        {
            if (c == '(')
            {
                _state = 4;
            }
            else if ((c >= '1' && c <= '9'))
            {
                _state = 1;
            }
            else if (c == '0')
            {
                _state = 5;
            }
            else
            {
                return;
            }

            Write(input, c);
        }
    }

    private static void Write(StringBuilder input, char c)
    {
        input.Append(c);
        Console.Write(c);
    }

    private void Backspace(StringBuilder input)
    {
        if (input.Length <= 0)
        {
            return;
        }


        input.Length--;
        Console.Write("\b \b");
    }
}
