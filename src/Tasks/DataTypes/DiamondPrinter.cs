using System.Text;

namespace DataTypes;

public static class DiamondPrinter
{
    private const char Symbol = 'X';

    public static void Print(int n)
    {
        Console.WriteLine(Build(n));
    }

    public static string Build(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "N должно быть больше нуля.");
        }

        if (n % 2 == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "N должно быть нечётным.");
        }

        var middle = n / 2;
        var result = new StringBuilder();

        for (var row = 0; row < n; row++)
        {
            // чем дальше строка от середины, тем ближе X к центру
            var halfWidth = middle - Math.Abs(row - middle);

            // строку заполняем пробелами, поэтому центр ромба остаётся пустым
            var line = new char[n];
            Array.Fill(line, ' ');

            line[middle - halfWidth] = Symbol;
            line[middle + halfWidth] = Symbol;

            if (row > 0)
            {
                result.AppendLine();
            }

            result.Append(line);
        }

        return result.ToString();
    }
}
