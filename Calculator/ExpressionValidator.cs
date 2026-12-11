namespace Calculator;

internal class ExpressionValidator
{
    private const string AllowedOperations = "+-/*";
    private readonly Stack<char> _roundBrackets = new();

    public bool Validate(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return true;
        }

        if (IsLastOrFirstCharacterAnOperationSymbol(input))
        {
            return false;
        }

        for (int i = 1; i < input.Length; i++)
        {
            if (!IsValidTransition(input[i - 1], input[i]))
            {
                return false;
            }
        }

        for (int i = 0; i < input.Length; i++)
        {
            if (IsCharOpeningRoundBracket(input[i]))
            {
                _roundBrackets.Push('(');
            }

            if (IsCharClosingRoundBracket(input[i]))
            {
                if (_roundBrackets.Count == 0)
                {
                    return false;
                }
                _roundBrackets.Pop();
            }
        }

        if (_roundBrackets.Count != 0)
        {
            return false;
        }

        return true;
    }


    private static bool IsValidTransition(char previous, char current)
    {
        if (IsCharAllowedOperation(previous))
        {
            bool result = char.IsDigit(current) || IsCharOpeningRoundBracket(current);
            return result;
        }

        if (char.IsDigit(previous))
        {
            bool result = char.IsDigit(current)
                || IsCharAllowedOperation(current)
                || IsCharClosingRoundBracket(current);

            return result;
        }

        if (IsCharOpeningRoundBracket(previous))
        {
            bool result = IsCharOpeningRoundBracket(current)
                || char.IsDigit(current)
                || current == '-';

            return result;
        }

        if (IsCharClosingRoundBracket(previous))
        {
            bool result = IsCharAllowedOperation(current)
                || IsCharClosingRoundBracket(current);

            return result;
        }

        return false;
    }

    private static bool IsCharOpeningRoundBracket(char c) => c == '(';
    private static bool IsCharClosingRoundBracket(char current) => current == ')';
    private static bool IsCharAllowedOperation(char c) => AllowedOperations.Contains(c);
    private static bool IsLastOrFirstCharacterAnOperationSymbol(string input) 
        => input[0] == '/' || input[0] == '*' || AllowedOperations.Contains(input[^1]);

}

