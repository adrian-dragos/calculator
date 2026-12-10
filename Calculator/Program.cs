using Calculator;

Console.Write("Enter calculation: ");

InputWriter reader = new();
string input = reader.Write();

//return;
//string input = "";

ExpressionNormalizer.Normalize(input);


Console.WriteLine();
try
{
    double result = AlgebraCalculator.Calculate(input);
    Console.WriteLine($"Result: {result}");
}
catch (Exception)
{
    Console.WriteLine($"Result: Error");
}
