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

            (int leftOperand, int leftOperandStartIndex) = GetLeftOperandFromExpression(expression, i);
            (int rightOperand, int rightOperandIndexEnd) = GetRightOperandFromExpression(expression, i);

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

            if (expression[0] == '-' && expression[1] == '-')
            {
                return int.Parse(expression[2..]);
            }

            (int leftOperand, int leftOperandStartIndex) = GetLeftOperandFromExpression(expression, i);
            (int rightOperand, int rightOperandIndexEnd) = GetRightOperandFromExpression(expression, i);

            int operationResult = PerformOperation(operation, leftOperand, rightOperand);
            string rewrittenExpressionWithPerformedOperation = RewriteExpressionWithOperationResult(expression, leftOperandStartIndex, rightOperandIndexEnd, operationResult);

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

    private static (int leftOperand, int leftOperandStartIndex) GetLeftOperandFromExpression(string expression, int operationIndex)
    {
        int i = operationIndex - 1;

        while (i >= 0 && char.IsDigit(expression[i]))
        {
            i--;
        }

        if (i == 0 && expression[i] == '-')
        {
            i--;
        }

        int leftOperandStartIndex = i + 1;
        int leftOperand = int.Parse(expression[leftOperandStartIndex..operationIndex]);

        return (leftOperand, leftOperandStartIndex);
    }

    private static (int rightOperand, int rightOperandEndIndex) GetRightOperandFromExpression(string expression, int operationIndex)
    {
        int i = operationIndex + 1;

        if (expression[i] == '-')
        {
            i++;
        }

        while (i < expression.Length && char.IsDigit(expression[i]))
        {
            i++;
        }

        int rightOperandEndIndex = i - 1;
        int rightOperand = int.Parse(expression[(operationIndex + 1)..(rightOperandEndIndex + 1)]);

        return (rightOperand, rightOperandEndIndex);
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