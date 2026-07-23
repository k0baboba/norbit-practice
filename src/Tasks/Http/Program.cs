using System.Text;
using HttpTasks;

Console.OutputEncoding = Encoding.UTF8;

// нужно для windows-1251, в которой отвечает ЦБ
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
httpClient.DefaultRequestHeaders.Add("User-Agent", "NorbitPractice/1.0");

Console.WriteLine("Задание 1. Курсы валют ЦБ РФ");

try
{
    var ratesClient = new CurrencyRatesClient(httpClient);
    var date = new DateOnly(2025, 1, 14);
    var rates = await ratesClient.GetRatesAsync(date);

    Console.WriteLine($"Получено валют: {rates.Count}");
    Console.WriteLine($"Курсы на {date:dd.MM.yyyy}:");

    foreach (var rate in rates.Where(r => r.CharCode is "USD" or "EUR" or "CNY" or "GBP"))
    {
        Console.WriteLine($"  {rate.CharCode} — {rate.Name}: {rate.Value} руб. за {rate.Nominal}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Не удалось получить курсы валют: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("Задание 2. Пользователи dummy.restapiexample.com");

var employeesClient = new EmployeesClient(httpClient);

try
{
    var created = await employeesClient.CreateEmployeeAsync("Ivan Petrov", 55000, 25);
    Console.WriteLine($"Ответ: {Shorten(created)}");

    Console.WriteLine();
    var employees = await employeesClient.GetEmployeesAsync();
    Console.WriteLine($"Ответ: {Shorten(employees)}");
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при обращении к API: {ex.Message}");
}

static string Shorten(string text, int maxLength = 600)
{
    text = text.Trim();
    return text.Length <= maxLength ? text : text[..maxLength] + "...";
}
