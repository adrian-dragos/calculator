using System.Text.RegularExpressions;

namespace Calculator;

internal static class AlgebraCalculator
{
    public static int Calculate(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return 0;
        }

        int result = PerformCalculation(expression);

        return result;
    }

    // Order of operations:
    // 1. Round brackets ()
    // 2. Multiplication (*) and division (/)
    // 3. Addition (+) and subtraction (-)
    private static int PerformCalculation(string expression)
    {
        // 1. find pair of round brackets and perform operations inside them if pair of brackets exists
        for (int i = 0; i < expression.Length; i++)
        {
            if (expression[i] != ')')
            {
                continue;
            }

            int closingRoundBracketIndex = i;

            for (int j = i - 1; j >= 0; j--)
            {
                if (expression[j] != '(')
                {
                    continue;
                }

                int openingRoundBracketIndex = j;
                string expressionInsideRoundBrackets = expression[(openingRoundBracketIndex + 1)..closingRoundBracketIndex];

                int resultOfExpressionInsideRoundBrackets = PerformCalculation(expressionInsideRoundBrackets);
                string rewrittenExpressionWithPerformedOperation = RewriteExpressionWithOperationResult(expression, openingRoundBracketIndex, closingRoundBracketIndex, resultOfExpressionInsideRoundBrackets);

                if (!int.TryParse(rewrittenExpressionWithPerformedOperation, out int result))
                {
                    return PerformCalculation(rewrittenExpressionWithPerformedOperation);
                }

                return result;
            }
        }

        // 2. find multiplication or division between two numbers and performs the operation in operation exists
        for (int i = 0; i < expression.Length; i++)
        {
            char operation = expression[i];
            if (operation != '*' && operation != '/')
            {
                continue;
            }

            int operationIndex = i;

            // get left operand 
            int j;
            for (j = operationIndex - 1; j >= 0 && char.IsDigit(expression[j]); j--) { }

            if (j == 0 && expression[j] == '-')
            {
                j--;
            }

            int leftOperandStartIndex = j + 1;
            int leftOperand = int.Parse(expression[leftOperandStartIndex..operationIndex]);

            // get right operand
            j = operationIndex + 1;
            if (expression[j] == '-')
            {
                j++;
            }
            for (; j < expression.Length && char.IsDigit(expression[j]); j++) { }

            int rightOperandIndexEnd = j - 1;
            int rightOperand = int.Parse(expression[(operationIndex + 1)..(rightOperandIndexEnd + 1)]);

            int operationResult = PerformOperation(operation, leftOperand, rightOperand);
            string rewrittenExpressionWithPerformedOperation = RewriteExpressionWithOperationResult(expression, leftOperandStartIndex, rightOperandIndexEnd, operationResult);

            if (!int.TryParse(rewrittenExpressionWithPerformedOperation, out int result))
            {
                return PerformCalculation(rewrittenExpressionWithPerformedOperation);
            }

            return result;
        }

        // 3. find addition or deletion between two numbers and performs the operation if operation exists
        for (int i = 0; i < expression.Length; i++)
        {
            char operation = expression[i];
            if (operation != '+' && (operation != '-' || i == 0))
            {
                continue;
            }
            int operationIndex = i;

            // get left operand 
            int j;
            for (j = operationIndex - 1; j >= 0 && (char.IsDigit(expression[j]) || expression[j] == '-'); j--) { }

            int leftOperandStartIndex = j + 1;
            int leftOperand = int.Parse(expression[leftOperandStartIndex..operationIndex]);

            // get right operand
            j = operationIndex + 1;
            if (operation == '-' || operation == '+')
            {
                j++;
            }
            for (; j < expression.Length && char.IsDigit(expression[j]); j++) { }

            int rightOperandEndIndex = j - 1;
            int rightOperand = int.Parse(expression[(operationIndex + 1)..(rightOperandEndIndex + 1)]);

            // expression after operation
            int operationResult = PerformOperation(operation, leftOperand, rightOperand);
            string rewrittenExpressionWithPerformedOperation = RewriteExpressionWithOperationResult(expression, leftOperandStartIndex, rightOperandEndIndex, operationResult);

            if (!int.TryParse(rewrittenExpressionWithPerformedOperation, out int result))
            {
                return PerformCalculation(rewrittenExpressionWithPerformedOperation);
            }

            return result;
        }

        if (!int.TryParse(expression, out int number))
        {
            throw new Exception("Something went wrong!");
        }

        return number;
    }

    private static string RewriteExpressionWithOperationResult(string expression, int leftOperandStartIndex, int rightOperandEndIndex, int operationResult)
         => expression[..leftOperandStartIndex] + operationResult + expression[(rightOperandEndIndex + 1)..];

    private static int PerformOperation(char operation, int leftOperand, int rightOperand)
        => operation switch
        {
            '+' => leftOperand + rightOperand,
            '-' => leftOperand - rightOperand,
            '*' => leftOperand * rightOperand,
            '/' => leftOperand / rightOperand,
            _ => throw new ArgumentException("Invalid operation!")
        };
}