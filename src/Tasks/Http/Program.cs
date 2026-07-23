using System.Text;
using System.Xml;
using HttpTasks;

Console.OutputEncoding = Encoding.UTF8;

// Провайдер кодовых страниц нужен для windows-1251, в которой отвечает Банк России.
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
httpClient.DefaultRequestHeaders.Add("User-Agent", "NorbitPractice/1.0");

Console.WriteLine("Задание 1. Курсы валют Банка России");

try
{
    var ratesClient = new CurrencyRatesClient(httpClient);
    var date = new DateOnly(2025, 1, 14);
    var rates = await ratesClient.GetRatesAsync(date);

    Console.WriteLine($"Получено валют: {rates.Count}");
    Console.WriteLine($"Курсы на {date:dd.MM.yyyy}:");

    foreach (var rate in rates.Where(item => item.CharCode is "USD" or "EUR" or "CNY" or "GBP"))
    {
        Console.WriteLine($"  {rate.CharCode} — {rate.Name}: {rate.Value} руб. за {rate.Nominal}");
    }
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"Не удалось обратиться к сервису Банка России: {ex.Message}");
}
catch (TaskCanceledException)
{
    Console.WriteLine("Сервис Банка России не ответил за отведённое время.");
}
catch (XmlException ex)
{
    Console.WriteLine($"Не удалось разобрать XML с курсами валют: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("Задание 2. Пользователи сервиса dummy.restapiexample.com");

var employeesClient = new EmployeesClient(httpClient);

try
{
    var created = await employeesClient.CreateEmployeeAsync("Ivan Petrov", 55000, 25);
    Console.WriteLine($"Ответ: {Shorten(created)}");

    Console.WriteLine();
    var employees = await employeesClient.GetEmployeesAsync();
    Console.WriteLine($"Ответ: {Shorten(employees)}");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"Не удалось обратиться к сервису пользователей: {ex.Message}");
}
catch (TaskCanceledException)
{
    Console.WriteLine("Сервис пользователей не ответил за отведённое время.");
}

// Длинные ответы сервисов обрезаются, чтобы вывод оставался читаемым.
static string Shorten(string text, int maxLength = 600)
{
    text = text.Trim();
    return text.Length <= maxLength ? text : text[..maxLength] + "...";
}
