using System.Text;

namespace DataTypes;

/// <summary>
/// Построение ромба из символов «X» с пустым центром.
/// </summary>
public static class DiamondPrinter
{
    private const char Symbol = 'X';

    /// <summary>
    /// Выводит ромб на экран.
    /// </summary>
    /// <param name="n">Длина диагонали, положительное нечётное число.</param>
    public static void Print(int n)
    {
        Console.WriteLine(Build(n));
    }

    /// <summary>
    /// Формирует ромб в виде строки.
    /// </summary>
    /// <param name="n">Длина диагонали, положительное нечётное число.</param>
    /// <returns>Строка с изображением ромба.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Значение N не положительное или чётное.</exception>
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
            // Чем дальше строка от середины, тем ближе символы к центру.
            var halfWidth = middle - Math.Abs(row - middle);

            // Строка заполняется пробелами, поэтому центр ромба остаётся пустым.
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
