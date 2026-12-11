namespace Calculator;

using System.Text;

internal sealed class InputWriter
{
    public string Input => _inputSb.ToString();
    private readonly StringBuilder _inputSb = new();
    private readonly Stack<char> _roundBrackets = new();
    private short _state = 0;

    public string Write()
    {

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                break;
            }

            WriteIfAllowed(key.KeyChar);
        }

        string result = _inputSb.ToString();

        return result;
    }

    // TODO: figure out how to make private without breaking tests
    public void WriteIfAllowed(char c)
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
                _roundBrackets.Push('(');
            }
            else
            {
                return;
            }
            Write(_inputSb, c);
            return;
        }

        if (_state == 1)
        {
            if (c >= '0' && c <= '9')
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
                _roundBrackets.Push('(');
            }
            else if (c == ')')
            {
                if (_roundBrackets.Count() == 0)
                {
                    return;
                }

                _state = 3;
                _roundBrackets.Pop();
            }
            else
            {
                return;
            }
            Write(_inputSb, c);
            return;
        }

        if (_state == 2)
        {
            if ("+-/*".Contains(c))
            {
                _state = 2;
                Backspace(_inputSb);
            }
            else if (c >= '1' && c <= '9')
            {
                _state = 1;
            }
            else if (c == '0')
            {
                _state = 5;
            }
            else if (c == '(')
            {
                _state = 4;
                _roundBrackets.Push('(');
            }
            else
            {
                return;
            }
            Write(_inputSb, c);
            return;
        }

        if (_state == 3)
        {
            if (c == ')')
            {
                _state = 3;

                if (_roundBrackets.Count() == 0)
                {
                    return;
                }
                _roundBrackets.Pop();
            }
            else if (c == '(')
            {
                _state = 6;
                _roundBrackets.Push('(');
            }
            else if ("+-/*".Contains(c))
            {
                _state = 2;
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

            Write(_inputSb, c);
            return;
        }

        if (_state == 4)
        {
            if (c == '(')
            {
                _state = 4;
                _roundBrackets.Push('(');
            }
            else if (c == '0')
            {
                _state = 5;
            }
            else if ((c >= '1' && c <= '9'))
            {
                _state = 1;
            }
            else if ((c == '-'))
            {
                _state = 2;
            }
            else
            {
                return;
            }
            Write(_inputSb, c);
            return;
        }

        if (_state == 5)
        {
            if (c == '0')
            {
                _state = 5;
                Backspace(_inputSb);
            }
            else if (c >= '1' && c <= '9')
            {
                if (_inputSb.Length >= 1 && _inputSb[^1] == '0')
                {
                    Backspace(_inputSb);
                }
                _state = 1;
            }
            else if ("+-/*".Contains(c))
            {
                _state = 2;
            }
            else if (c == '(')
            {
                _state = 4;
                _roundBrackets.Push('(');
            }
            else
            {
                return;
            }

            Write(_inputSb, c);
            return;
        }

        if (_state == 6)
        {
            if (c == '(')
            {
                _state = 4;
                _roundBrackets.Push('(');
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

            Write(_inputSb, c);
            return;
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
