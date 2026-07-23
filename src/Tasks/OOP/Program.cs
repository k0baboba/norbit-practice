using System.Text;
using OopShapes;

Console.OutputEncoding = Encoding.UTF8;

var rectangle = new Rectangle(10, 20, 5, 3);
Console.WriteLine(rectangle);
Console.WriteLine($"Периметр: {rectangle.Perimeter}");
Console.WriteLine($"Площадь: {rectangle.Area}");

rectangle.Width = 8;
rectangle.Height = 4;
Console.WriteLine();
Console.WriteLine("После изменения размеров на 8 x 4:");
Console.WriteLine(rectangle);

Console.WriteLine();

try
{
    rectangle.Width = -5;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Ширина -5 не принята, параметр {ex.ParamName}");
}

try
{
    var invalid = new Rectangle(0, 0, 10, -1);
    Console.WriteLine(invalid);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Высота -1 не принята, параметр {ex.ParamName}");
}

Console.WriteLine();
Console.WriteLine($"Объект остался прежним: {rectangle}");
