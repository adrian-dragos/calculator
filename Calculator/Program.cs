using Calculator;

//Console.Write("Enter calculation: ");

//InputWriter reader = new();
//string input = reader.Write();
string input = AlgebraCalculator.TestInput;


Console.WriteLine();
try
{
    double result = AlgebraCalculator.Calculate(input, true);
    Console.WriteLine($"Result: {result}");
}
catch (Exception e)
{
    Console.WriteLine($"Result: Error");
}
