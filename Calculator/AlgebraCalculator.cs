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

        double result = PerfromCalculation(expression);

        return result;
    }

    // Order of operations:
    // 1. Round brackets ()
    // 2. Multiplication (*) and division (/)
    // 3. Addition (+) and subtraction (-)
    private static double PerfromCalculation(string expresssion)
    {
        // 1. find brackets and perform operations inside brackets
        for (int i = 0; i < expresssion.Length; i++)
        {
            if (expresssion[i] != ')')
            {
                continue;
            }

            int clsoingRoundBracketIndex = i;

            for (int j = i - 1; j >= 0; j--)
            {
                if (expresssion[j] != '(')
                {
                    continue;
                }

                int openingRoundBracktIndex = j;
                string expressionInsideRoundBrackets = expresssion[(openingRoundBracktIndex + 1)..clsoingRoundBracketIndex];
                double resultOfExpressionInsideRoundBrackets = PerfromCalculation(expressionInsideRoundBrackets);

                string expressionAfterOpperation = string.Empty;
                if (j > 0)
                {
                    expressionAfterOpperation = expresssion[0..openingRoundBracktIndex];
                }

                expressionAfterOpperation += resultOfExpressionInsideRoundBrackets;

                if (i + 1 < expresssion.Length)
                {
                    expressionAfterOpperation += expresssion[(clsoingRoundBracketIndex + 1)..];
                }

                if (IsNumber(expressionAfterOpperation))
                {
                    return double.Parse(expressionAfterOpperation);
                }

                return PerfromCalculation(expressionAfterOpperation);
            }
        }

        // 2. find multiplication or devision between 2 numbers and perfroms the operation
        for (int i = 0; i < expresssion.Length; i++)
        {
            char operation = expresssion[i];
            if (operation != '*' && operation != '/')
            {
                continue;
            }

            int operationIndex = i;

            ThrowIfLeftOrRigthOperandIsInfinity(expresssion[operationIndex - 1], expresssion[(operationIndex + 1)..]);

            int j;
            for (j = operationIndex - 1; j >= 0 && (char.IsDigit(expresssion[j]) || expresssion[j] == '.'); j--) { }

            if (j == 0 && expresssion[j] == '-')
            {
                j--;
            }

            int leftOperandStartIndex = j + 1;

            double leftOperand = double.Parse(expresssion[leftOperandStartIndex..operationIndex]);

            j = operationIndex + 1;
            if (expresssion[j] == '-')
            {
                j++;
            }
            for (; j < expresssion.Length && (char.IsDigit(expresssion[j]) || expresssion[j] == '.'); j++) { }
            int rigthOperandIndexEnd = j - 1;

            double rightOperand = double.Parse(expresssion[(operationIndex + 1)..(rigthOperandIndexEnd + 1)]);


            string expressionAfterOpperation = string.Empty;

            if (j > 0)
            {
                expressionAfterOpperation += expresssion[0..leftOperandStartIndex];
            }

            double operationResult = PerformOperation(operation, leftOperand, rightOperand);
            expressionAfterOpperation += operationResult;

            if (rigthOperandIndexEnd < expresssion.Length - 1)
            {
                expressionAfterOpperation += expresssion[(rigthOperandIndexEnd + 1)..expresssion.Length];
            }

            if (IsNumber(expressionAfterOpperation))
            {
                return double.Parse(expressionAfterOpperation);
            }

            return PerfromCalculation(expressionAfterOpperation);
        }

        // 3. find addition or deletion between two numbers and perfroms the operation
        for (int i = 0; i < expresssion.Length; i++)
        {
            char operation = expresssion[i];
            if (operation != '+' && (operation != '-' || i == 0))
            {
                continue;
            }
            int operationIndex = i;

            ThrowIfLeftOrRigthOperandIsInfinity(expresssion[operationIndex - 1], expresssion[(operationIndex + 1)..]);

            int j;
            for (j = operationIndex - 1; j >= 0 && (char.IsDigit(expresssion[j]) || expresssion[j] == '-' || expresssion[j] == '.'); j--) { }
            int leftOperandStartIndex = j + 1;

            double leftOperand = double.Parse(expresssion[leftOperandStartIndex..operationIndex]);

            j = operationIndex + 1;
            if (operation == '-' || operation == '+')
            {
                j++;
            }
            for (; j < expresssion.Length && (char.IsDigit(expresssion[j]) || expresssion[j] == '.'); j++) { }
            int rightOperandEndIndex = j - 1;

            double rightOperand = double.Parse(expresssion[(operationIndex + 1)..(rightOperandEndIndex + 1)]);


            string expresionAfterOperation = string.Empty;

            if (leftOperandStartIndex > 0)
            {
                expresionAfterOperation += expresssion[0..leftOperandStartIndex];
            }

            double operationResult = PerformOperation(operation, leftOperand, rightOperand);
            expresionAfterOperation += operationResult;

            if (rightOperandEndIndex < expresssion.Length - 1)
            {
                expresionAfterOperation += expresssion[(rightOperandEndIndex + 1)..];
            }

            if (IsNumber(expresionAfterOperation))
            {
                return double.Parse(expresionAfterOperation);
            }

            return PerfromCalculation(expresionAfterOperation);
        }

        if (!double.TryParse(expresssion, out double number))
        {
            throw new Exception("Something went wrong!");
        }

        return number;
    }

    private static void ThrowIfLeftOrRigthOperandIsInfinity(char leftOperand, string rightExpression)
    {
        bool isLeftOperandInfinity = CheckIfItIsInfity(leftOperand.ToString());
        bool isRigthOperandInfinity = rightExpression[0] == '-' ? CheckIfItIsInfity(rightExpression[1].ToString())
            : CheckIfItIsInfity(rightExpression[0].ToString());

        if (isLeftOperandInfinity || isRigthOperandInfinity)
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

        if (CheckIfItIsInfity(s))
        {
            return true;
        }

        return false;
    }

    private static bool CheckIfItIsInfity(string s)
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