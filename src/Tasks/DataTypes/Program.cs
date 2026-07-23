using System.Text;
using DataTypes;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Задание 1. Сложные проценты:");
Console.WriteLine(CompoundInterestCalculator.Calculate(1000m, 3, 10m));

Console.WriteLine();
Console.WriteLine("Задание 2. Ромб при N = 5:");
DiamondPrinter.Print(5);

Console.WriteLine();
Console.WriteLine("Ромб при N = 9:");
DiamondPrinter.Print(9);

Console.WriteLine();

try
{
    CompoundInterestCalculator.Calculate(-100m, 3, 10m);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Вклад -100 не принят, параметр {ex.ParamName}");
}

try
{
    DiamondPrinter.Build(4);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"N = 4 не принято, параметр {ex.ParamName}");
}
