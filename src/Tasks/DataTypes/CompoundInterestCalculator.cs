using System.Globalization;
using System.Text;

namespace DataTypes;

/// <summary>
/// Расчёт сложных процентов по годам.
/// </summary>
public static class CompoundInterestCalculator
{
    /// <summary>
    /// Формирует строку с расчётом накоплений по годам.
    /// </summary>
    /// <param name="initialDeposit">Начальный вклад, положительное число.</param>
    /// <param name="years">Количество лет, положительное целое число.</param>
    /// <param name="interestRate">Годовая процентная ставка, положительное число.</param>
    /// <returns>Строка, где для каждого года указана сумма, округлённая до 2 знаков.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Любой из параметров не положителен.</exception>
    public static string Calculate(decimal initialDeposit, int years, decimal interestRate)
    {
        if (initialDeposit <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialDeposit), "Вклад должен быть больше нуля.");
        }

        if (years <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(years), "Количество лет должно быть больше нуля.");
        }

        if (interestRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(interestRate), "Ставка должна быть больше нуля.");
        }

        // Для ставки 10% коэффициент роста равен 1.1.
        var growthFactor = 1 + interestRate / 100m;

        var result = new StringBuilder();
        var amount = initialDeposit;

        for (var year = 1; year <= years; year++)
        {
            amount *= growthFactor;
            var rounded = Math.Round(amount, 2, MidpointRounding.AwayFromZero);

            // InvariantCulture нужен, чтобы разделителем была точка, как в примере задания.
            var line = string.Format(CultureInfo.InvariantCulture, "Год {0}: {1:F2} руб.", year, rounded);

            if (year > 1)
            {
                result.AppendLine();
            }

            result.Append(line);
        }

        return result.ToString();
    }
}
