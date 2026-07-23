using System.Globalization;
using System.Text;

namespace DataTypes;

public static class CompoundInterestCalculator
{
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

        // для ставки 10% получится 1.1
        var growthFactor = 1 + interestRate / 100m;

        var result = new StringBuilder();
        var amount = initialDeposit;

        for (var year = 1; year <= years; year++)
        {
            amount *= growthFactor;
            var rounded = Math.Round(amount, 2, MidpointRounding.AwayFromZero);

            // InvariantCulture, чтобы разделителем была точка, как в примере задания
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
