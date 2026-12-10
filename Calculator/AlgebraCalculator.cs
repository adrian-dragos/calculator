using System.Text.RegularExpressions;

namespace Calculator;

internal static class AlgebraCalculator
{
    public static string TestInput = "1+(13+24-2)";

    public static double Calculate(string input, bool test = false)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return 0;
        }

        double result = Perform(input);

        return result;
    }

    private static double Perform(string input)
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
                        double result = Perform(temp);

                        string newInput = string.Empty;
                        if (j > 0)
                        {
                            newInput = input[0..j];
                        }

                        newInput += result;

                        if (i + 1 < input.Length)
                        {
                            newInput += input[(i + 1)..];
                        }

                        if (IsNumber(newInput))
                        {
                            return double.Parse(newInput);
                        }

                        return Perform(newInput);

                    }
                }
            }
        }

        // find multiplication or devision between 2 numbers
        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == '*' || input[i] == '/')
            {
                if (CheckIfItIsInfity(input[i - 1].ToString()) || CheckIfItIsInfity(input[i + 1].ToString()))
                {
                    throw new InvalidOperationException();
                }

                int j;
                for (j = i - 1; j >= 0 && (char.IsDigit(input[j]) || input[j] == '.'); j--) { }

                if (j == 0 && input[j] == '-')
                {
                    j--;
                }
                j++;

                double opperand1 = double.Parse(input[j..i]);

                int k = i + 1;
                if (input[k] == '-')
                {
                    k++;
                }
                for (; k < input.Length && (char.IsDigit(input[k]) || input[k] == '.'); k++) { }
                k--;

                double opperand2 = double.Parse(input[(i + 1)..(k + 1)]);

                double operationResult = 0;
                if (input[i] == '*')
                {
                    operationResult = opperand1 * opperand2;
                }
                else
                {
                    operationResult = opperand1 / opperand2;
                }

                string newInput = string.Empty;

                if (j > 0)
                {
                    newInput += input[0..j];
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

                return Perform(newInput);
            }
        }

        // find addition or deletion between two numbers
        for (int i = 0; i < input.Length; i++)
        {
            if (i != 0 && (input[i] == '+' || input[i] == '-'))
            {
                if (CheckIfItIsInfity(input[i - 1].ToString()) || CheckIfItIsInfity(input[i + 1].ToString()))
                {
                    throw new InvalidOperationException();
                }

                int j;
                for (j = i - 1; j >= 0 && (char.IsDigit(input[j]) || input[j] == '-' || input[j] == '.'); j--) { }

                j++;

                double opperand1 = double.Parse(input[j..i]);

                int k = i + 1;
                if (input[i] == '-' || input[i] == '+')
                {
                    k++;
                }
                for (; k < input.Length && (char.IsDigit(input[k]) || input[k] == '.'); k++) { }
                k--;

                double opperand2 = double.Parse(input[(i + 1)..(k + 1)]);

                double operationResult = 0;
                if (input[i] == '+')
                {
                    operationResult = opperand1 + opperand2;
                }
                else
                {
                    operationResult = opperand1 - opperand2;
                }

                string newInput = string.Empty;

                if (j > 0)
                {
                    newInput += input[0..j];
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

                return Perform(newInput);
            }
        }

        if (double.TryParse(input, out double number))
        {
            return number;
        }

        return 0;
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
}