using Calculator;

//Console.Write("Enter calculation: ");

//InputWriter reader = new();
//string input = reader.Write();
string input = AlgebraCalculator.TestInput;
ExpressionNormalizer.Normalize(input);


Console.WriteLine();
try
{
    double result = AlgebraCalculator.Calculate(input, true);
    Console.WriteLine($"Result: {result}");
}
catch (Exception)
{
    Console.WriteLine($"Result: Error");
}
