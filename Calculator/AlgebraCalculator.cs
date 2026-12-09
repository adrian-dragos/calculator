using Calculator.Exceptions;
using System.Text.RegularExpressions;

namespace Calculator;

internal static class AlgebraCalculator
{
    public static string input = "1+(13+24-2)";

    public static double Calculate(string input, bool test = false)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return 0;
        }

        double result = M1(input);

        return result;
    }

    private static double M1(string input)
    {

        // solve brackets
        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == ')')
            {
                for (int j = i - 1; j >= 0; j--)
                {
                    if (input[j] == '(')
                    {
                        string temp = input[(j + 1)..i];
                        double result = M1(temp);

                        string newInput = string.Empty;
                        if (j > 0)
                        {
                            newInput = input[0..j];
                        }
                        newInput += result;

                        if (IsNumber(newInput))
                        {
                            return double.Parse(newInput);
                        }

                        return M1(newInput);

                    }
                }
            }
        }

        // find multiplication or devision between 2 numbers
        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == '*' || input[i] == '/')
            {
                int j;
                for (j = i - 1; j >= 0 && char.IsDigit(input[j]); j--) { }
                j++;

                double oppereand1 = double.Parse(input[j..i]);

                int k;
                for (k = i + 1; k < input.Length && char.IsDigit(input[k]); k++) { }
                k--;

                double opperand2 = double.Parse(input[(i + 1)..(k + 1)]);

                if (oppereand1 == double.PositiveInfinity || oppereand1 == double.PositiveInfinity)
                {
                    throw new InvalidOperationException();
                }

                double operationResult = 0;
                if (input[i] == '*')
                {
                    operationResult = oppereand1 * opperand2;
                }
                else
                {
                    operationResult = oppereand1 / opperand2;
                }

                string newInput = string.Empty;

                if (j > 0)
                {
                    newInput += input[0..(j - 1)];
                }

                newInput += operationResult;

                if (k < input.Length - 1)
                {
                    newInput += input[(k + 1)..input.Length];
                }

                if (IsNumber(newInput))
                {
                    return double.Parse(newInput);
                }

                return M1(newInput);
            }
        }

        // find addition or deletion between two numbers
        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == '+' || input[i] == '-')
            {
                int j;
                for (j = i - 1; j >= 0 && char.IsDigit(input[j]); j--) { }
                j++;

                double oppereand1 = double.Parse(input[(j)..i]);

                int k;
                for (k = i + 1; k < input.Length && char.IsDigit(input[k]); k++) { }
                k--;

                double opperand2 = double.Parse(input[(i + 1)..(k + 1)]);

                if (oppereand1 == double.PositiveInfinity || oppereand1 == double.PositiveInfinity)
                {
                    throw new InvalidOperationException();
                }

                double operationResult = 0;
                if (input[i] == '+')
                {
                    operationResult = oppereand1 + opperand2;
                }
                else
                {
                    operationResult = oppereand1 - opperand2;
                }

                string newInput = string.Empty;

                if (j > 0)
                {
                    newInput += input[0..(j - 1)];
                }

                newInput += operationResult;

                if (k < input.Length - 1)
                {
                    newInput += input[(k + 1)..input.Length];
                }

                if (IsNumber(newInput))
                {
                    return double.Parse(newInput);
                }

                return M1(newInput);
            }
        }



        return 0;
    }

    private static bool IsNumber(string newInput)
        => Regex.IsMatch(newInput, @"^\d+(\.\d+)?$");
}