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
            if (expresssion[i] == ')')
            {
                for (int j = i - 1; j >= 0; j--)
                {
                    if (expresssion[j] == '(')
                    {
                        string expressionInsideRoundBrackets = expresssion[(j + 1)..i];
                        double resultOfExpressionInsideRoundBrackets = PerfromCalculation(expressionInsideRoundBrackets);

                        string newInput = string.Empty;
                        if (j > 0)
                        {
                            newInput = expresssion[0..j];
                        }

                        newInput += resultOfExpressionInsideRoundBrackets;

                        if (i + 1 < expresssion.Length)
                        {
                            newInput += expresssion[(i + 1)..];
                        }

                        if (IsNumber(newInput))
                        {
                            return double.Parse(newInput);
                        }

                        return PerfromCalculation(newInput);

                    }
                }
            }
        }

        // find multiplication or devision between 2 numbers and perfroms the operation
        for (int i = 0; i < expresssion.Length; i++)
        {
            char operation = expresssion[i];
            if (operation == '*' || operation == '/')
            {
                ThrowIfLeftOrRigthOperandIsInfinity(expresssion[i - 1], expresssion[i + 1]);

                int j;
                for (j = i - 1; j >= 0 && (char.IsDigit(expresssion[j]) || expresssion[j] == '.'); j--) { }

                if (j == 0 && expresssion[j] == '-')
                {
                    j--;
                }
                j++;

                double leftOperand = double.Parse(expresssion[j..i]);

                int k = i + 1;
                if (expresssion[k] == '-')
                {
                    k++;
                }
                for (; k < expresssion.Length && (char.IsDigit(expresssion[k]) || expresssion[k] == '.'); k++) { }
                k--;

                double rightOperand = double.Parse(expresssion[(i + 1)..(k + 1)]);


                string newInput = string.Empty;

                if (j > 0)
                {
                    newInput += expresssion[0..j];
                }

                double operationResult = PerformOperation(operation, leftOperand, rightOperand);
                newInput += operationResult;

                if (k < expresssion.Length - 1)
                {
                    newInput += expresssion[(k + 1)..expresssion.Length];
                }

                if (IsNumber(newInput))
                {
                    return double.Parse(newInput);
                }

                return PerfromCalculation(newInput);
            }
        }

        // find addition or deletion between two numbers and perfroms the operation
        for (int i = 0; i < expresssion.Length; i++)
        {
            char operation = expresssion[i];
            if (operation == '+' || (operation == '-' && i != 0))
            {
                ThrowIfLeftOrRigthOperandIsInfinity(expresssion[i - 1], expresssion[i + 1]);

                int j;
                for (j = i - 1; j >= 0 && (char.IsDigit(expresssion[j]) || expresssion[j] == '-' || expresssion[j] == '.'); j--) { }

                j++;

                double leftOperand = double.Parse(expresssion[j..i]);

                int k = i + 1;
                if (operation == '-' || operation == '+')
                {
                    k++;
                }
                for (; k < expresssion.Length && (char.IsDigit(expresssion[k]) || expresssion[k] == '.'); k++) { }
                k--;

                double rightOperand = double.Parse(expresssion[(i + 1)..(k + 1)]);


                string newInput = string.Empty;

                if (j > 0)
                {
                    newInput += expresssion[0..j];
                }

                double operationResult = PerformOperation(operation, leftOperand, rightOperand);
                newInput += operationResult;

                if (k < expresssion.Length - 1)
                {
                    newInput += expresssion[(k + 1)..expresssion.Length];
                }

                if (IsNumber(newInput))
                {
                    return double.Parse(newInput);
                }

                return PerfromCalculation(newInput);
            }
        }

        if (!double.TryParse(expresssion, out double number))
        {
            throw new Exception("Something went wrong!");
        }

        return number;
    }

    private static void ThrowIfLeftOrRigthOperandIsInfinity(char leftOperand, char rightOpearnd)
    {
        if (!CheckIfItIsInfity(leftOperand.ToString()) && !CheckIfItIsInfity(rightOpearnd.ToString()))
        {
            return;
        }

        throw new InvalidOperationException();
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
            return d == double.PositiveInfinity || d == double.NegativeInfinity;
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