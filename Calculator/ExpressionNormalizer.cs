using System.Text;

namespace Calculator;

internal static class ExpressionNormalizer
{
    public static string Normalize(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return expression;
        }

        expression = RemoveIfExpressionEndsInOperation(expression);
        expression = AddClosedRoundBracketsIfMissing(expression);
        expression = NormalizeImplicitMultiplication(expression);

        string result = expression;
        return result;
    }

    private static string AddClosedRoundBracketsIfMissing(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return expression;
        }

        Stack<char> roundBrackets = new();
        foreach (char c in expression)
        {
            if (c == '(') 
            { 
                roundBrackets.Push('('); 
            }
            else if (c ==  ')') 
            { 
                roundBrackets.Pop(); 
            }
        }

        string result = expression + new string(')', roundBrackets.Count);
        return result;
    }

    private static string NormalizeImplicitMultiplication(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return expression;
        }

        StringBuilder sb = new();
        sb.Append(expression[0]);

        for (int i = 1; i < expression.Length; i++)
        {
            if (IsImplicitMultiplication(expression[i - 1], expression[i]))
            {
                sb.Append('*');
            }

            sb.Append(expression[i]);
        }

        string result = sb.ToString();
        return result;
    }
    private static string RemoveIfExpressionEndsInOperation(string expression)
    => expression.TrimEnd('+', '-', '/', '*');

    private static bool IsImplicitMultiplication(char firstChar, char secondChar) 
        => IsDigitFollowedByOpenedRoundBracket(firstChar, secondChar) 
        || IsClosedRoundBracketFollowedByDigit(firstChar, secondChar) 
        || IsClosedRoundBracketFollowedByOpenedRoundBracket(firstChar, secondChar);

    private static bool IsClosedRoundBracketFollowedByOpenedRoundBracket(char firstChar, char secondChar) => firstChar == ')' && secondChar == '(';

    private static bool IsClosedRoundBracketFollowedByDigit(char firstChar, char secondChar) => firstChar == ')' && char.IsDigit(secondChar);

    private static bool IsDigitFollowedByOpenedRoundBracket(char firstChar, char secondChar) => char.IsDigit(firstChar) && secondChar == '(';
}
