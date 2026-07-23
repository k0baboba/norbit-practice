using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace HttpTasks;

/// <summary>
/// Курс одной валюты на заданную дату.
/// </summary>
/// <param name="CharCode">Буквенный код валюты, например USD.</param>
/// <param name="Name">Название валюты.</param>
/// <param name="Nominal">Номинал, за который указан курс.</param>
/// <param name="Value">Курс в рублях.</param>
public record CurrencyRate(string CharCode, string Name, int Nominal, decimal Value);

/// <summary>
/// Клиент для получения курсов валют с сайта Банка России.
/// </summary>
public class CurrencyRatesClient
{
    private const string BaseUrl = "https://www.cbr.ru/scripts/XML_daily.asp";

    private readonly HttpClient _httpClient;

    /// <summary>
    /// Создаёт клиент.
    /// </summary>
    /// <param name="httpClient">HTTP-клиент для выполнения запросов.</param>
    public CurrencyRatesClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Загружает курсы валют на указанную дату.
    /// </summary>
    /// <param name="date">Дата, на которую нужны курсы.</param>
    /// <returns>Список курсов валют.</returns>
    /// <exception cref="HttpRequestException">Сервис вернул неуспешный код ответа.</exception>
    public async Task<IReadOnlyList<CurrencyRate>> GetRatesAsync(DateOnly date)
    {
        // Без InvariantCulture символ «/» в шаблоне заменится на «.», и адрес получится другим.
        var formattedDate = date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        var requestUrl = $"{BaseUrl}?date_req={formattedDate}";

        Console.WriteLine($"GET {requestUrl}");

        using var response = await _httpClient.GetAsync(requestUrl);
        Console.WriteLine($"Статус ответа: {(int)response.StatusCode} {response.StatusCode}");
        response.EnsureSuccessStatusCode();

        // Ответ приходит в кодировке windows-1251, поэтому байты декодируются явно.
        var bytes = await response.Content.ReadAsByteArrayAsync();
        var xml = Encoding.GetEncoding(1251).GetString(bytes);

        var document = XDocument.Parse(xml);
        var rates = new List<CurrencyRate>();

        foreach (var element in document.Descendants("Valute"))
        {
            var charCode = element.Element("CharCode")?.Value ?? string.Empty;
            var name = element.Element("Name")?.Value ?? string.Empty;
            var nominal = int.Parse(element.Element("Nominal")?.Value ?? "1", CultureInfo.InvariantCulture);

            // В исходном XML дробная часть отделена запятой.
            var valueText = (element.Element("Value")?.Value ?? "0").Replace(',', '.');
            var value = decimal.Parse(valueText, CultureInfo.InvariantCulture);

            rates.Add(new CurrencyRate(charCode, name, nominal, value));
        }

        return rates;
    }
}
