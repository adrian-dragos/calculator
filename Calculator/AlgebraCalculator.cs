using System.Text.RegularExpressions;

namespace Calculator;

internal static class AlgebraCalculator
{
    public static double Calculate(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return 0;
        }

        double result = PerformCalculation(expression);

        return result;
    }

    // Order of operations:
    // 1. Round brackets ()
    // 2. Multiplication (*) and division (/)
    // 3. Addition (+) and subtraction (-)
    private static double PerformCalculation(string expression)
    {
        // 1. find brackets and perform operations inside brackets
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
                double resultOfExpressionInsideRoundBrackets = PerformCalculation(expressionInsideRoundBrackets);

                string expressionAfterOperation = string.Empty;
                if (openingRoundBracketIndex > 0)
                {
                    expressionAfterOperation = expression[0..openingRoundBracketIndex];
                }

                expressionAfterOperation += resultOfExpressionInsideRoundBrackets;

                if (closingRoundBracketIndex + 1 < expression.Length)
                {
                    expressionAfterOperation += expression[(closingRoundBracketIndex + 1)..];
                }

                if (IsNumber(expressionAfterOperation))
                {
                    return double.Parse(expressionAfterOperation);
                }

                return PerformCalculation(expressionAfterOperation);
            }
        }

        // 2. find multiplication or division between 2 numbers and performs the operation
        for (int i = 0; i < expression.Length; i++)
        {
            char operation = expression[i];
            if (operation != '*' && operation != '/')
            {
                continue;
            }

            int operationIndex = i;

            ThrowIfLeftOrRightOperandIsInfinity(expression[operationIndex - 1], expression[(operationIndex + 1)..]);

            // get left operand 
            int j;
            for (j = operationIndex - 1; j >= 0 && (char.IsDigit(expression[j]) || expression[j] == '.'); j--) { }

            if (j == 0 && expression[j] == '-')
            {
                j--;
            }

            int leftOperandStartIndex = j + 1;
            double leftOperand = double.Parse(expression[leftOperandStartIndex..operationIndex]);

            // get right operand
            j = operationIndex + 1;
            if (expression[j] == '-')
            {
                j++;
            }
            for (; j < expression.Length && (char.IsDigit(expression[j]) || expression[j] == '.'); j++) { }

            int rightOperandIndexEnd = j - 1;
            double rightOperand = double.Parse(expression[(operationIndex + 1)..(rightOperandIndexEnd + 1)]);

            // expression after operation
            double operationResult = PerformOperation(operation, leftOperand, rightOperand);
            string expressionAfterOperation = UpdateExpressionWithOperationResult(expression, leftOperandStartIndex, rightOperandIndexEnd, operationResult);

            // calculate new expression or return if we have an result
            if (IsNumber(expressionAfterOperation))
            {
                return double.Parse(expressionAfterOperation);
            }

            return PerformCalculation(expressionAfterOperation);
        }

        // 3. find addition or deletion between two numbers and performs the operation
        for (int i = 0; i < expression.Length; i++)
        {
            char operation = expression[i];
            if (operation != '+' && (operation != '-' || i == 0))
            {
                continue;
            }
            int operationIndex = i;

            ThrowIfLeftOrRightOperandIsInfinity(expression[operationIndex - 1], expression[(operationIndex + 1)..]);

            // get left operand 
            int j;
            for (j = operationIndex - 1; j >= 0 && (char.IsDigit(expression[j]) || expression[j] == '-' || expression[j] == '.'); j--) { }

            int leftOperandStartIndex = j + 1;
            double leftOperand = double.Parse(expression[leftOperandStartIndex..operationIndex]);

            // get right operand
            j = operationIndex + 1;
            if (operation == '-' || operation == '+')
            {
                j++;
            }
            for (; j < expression.Length && (char.IsDigit(expression[j]) || expression[j] == '.'); j++) { }

            int rightOperandEndIndex = j - 1;
            double rightOperand = double.Parse(expression[(operationIndex + 1)..(rightOperandEndIndex + 1)]);

            // expression after operation
            double operationResult = PerformOperation(operation, leftOperand, rightOperand);
            string expressionAfterOperation = UpdateExpressionWithOperationResult(expression, leftOperandStartIndex, rightOperandEndIndex, operationResult);

            if (IsNumber(expressionAfterOperation))
            {
                return double.Parse(expressionAfterOperation);
            }

            return PerformCalculation(expressionAfterOperation);
        }

        if (!double.TryParse(expression, out double number))
        {
            throw new Exception("Something went wrong!");
        }

        return number;
    }

    private static string UpdateExpressionWithOperationResult(string expression, int leftOperandStartIndex, int rightOperandEndIndex, double operationResult)
    {
        string expressionAfterOperation = string.Empty;

        if (leftOperandStartIndex > 0)
        {
            expressionAfterOperation += expression[0..leftOperandStartIndex];
        }

        expressionAfterOperation += operationResult;

        if (rightOperandEndIndex < expression.Length - 1)
        {
            expressionAfterOperation += expression[(rightOperandEndIndex + 1)..];
        }

        return expressionAfterOperation;
    }

    private static void ThrowIfLeftOrRightOperandIsInfinity(char leftOperand, string rightExpression)
    {
        bool isLeftOperandInfinity = CheckIfItIsInfinity(leftOperand.ToString());
        bool isRightOperandInfinity = rightExpression[0] == '-' ? CheckIfItIsInfinity(rightExpression[1].ToString())
            : CheckIfItIsInfinity(rightExpression[0].ToString());

        if (isLeftOperandInfinity || isRightOperandInfinity)
        {
            throw new InvalidOperationException();
        }

        return;
    }

    private static bool IsNumber(string s)
    {
        bool hasDecimalStructure = Regex.IsMatch(s, @"^-?\d+(\.\d+)?$");
        if (hasDecimalStructure)
        {
            return true;
        }

        if (CheckIfItIsInfinity(s))
        {
            return true;
        }

        return false;
    }

    private static bool CheckIfItIsInfinity(string s)
    {
        if (double.TryParse(s, out double d))
        {
            return d == double.PositiveInfinity;
        }

        return false;
    }

    private static double PerformOperation(char operation, double leftOperand, double rightOperand)
        => operation switch
        {
            '+' => leftOperand + rightOperand,
            '-' => leftOperand - rightOperand,
            '*' => leftOperand * rightOperand,
            '/' => leftOperand / rightOperand,
            _ => throw new ArgumentException("Invalid operation!")
        };
}