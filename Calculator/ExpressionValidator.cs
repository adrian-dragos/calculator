using System.Text;

namespace Calculator;

internal class ExpressionValidator
{
    public string Input => _inputSb.ToString();
    private readonly StringBuilder _inputSb = new();
    private readonly Stack<char> _roundBrackets = new();
    private State _state = 0;


    public bool Validate(string input)
    {
        foreach (char c in input) 
        {
            if (!Validate(c))
            {
                return false;
            }
        }

        return true;
    }

    private bool Validate(char c)
    {
        if (_state == State.S0)
        {
            if (char.IsDigit(c))
            {
                _state = State.S1;
            }
            else if (c >= '-')
            {
                _state = State.S5;
            }
            else if (c == '(')
            {
                _state = State.S4;
                _roundBrackets.Push('(');
            }
            else
            {
                return false;
            }

            return true;
        }

        if (_state == State.S1)
        {
            if (c >= '0' && c <= '9')
            {
                _state = State.S1;
            }
            else if ("+-/*".Contains(c))
            {
                _state = State.S2;
            }
            else if (c == ')')
            {
                if (_roundBrackets.Count == 0)
                {
                    return false;
                }

                _state = State.S3;
                _roundBrackets.Pop();
            }
            else
            {
                return false;
            }

            return true;
        }

        if (_state == State.S2)
        {
            if (char.IsDigit(c))
            {
                _state = State.S1;
            }
            else if (c == '(')
            {
                _state = State.S4;
                _roundBrackets.Push('(');
            }
            else
            {
                return false;
            }

            return true;
        }

        if (_state == State.S3)
        {
            if (c == ')')
            {
                _state = State.S3;

                if (_roundBrackets.Count == 0)
                {
                    return false;
                }
                _roundBrackets.Pop();
            }
            else if ("+-/*".Contains(c))
            {
                _state = State.S2;
            }
            else
            {
                return false;
            }

            return true; ;
        }

        if (_state == State.S4)
        {
            if (c == '(')
            {
                _state = State.S4;
                _roundBrackets.Push('(');
            }
            else if (char.IsDigit(c))
            {
                _state = State.S1;
            }
            else if (c == '-')
            {
                _state = State.S2;
            }
            else
            {
                return false;
            }

            return true;
        }

        if (_state == State.S5)
        {
            if (c == '(')
            {
                _state = State.S4;
                _roundBrackets.Push('(');
            }
            else if (char.IsDigit(c))
            {
                _state = State.S1;
            }
            else
            {
                return false;
            }

            return true;
        }

        return false;
    }
}

