using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace HttpTasks;

public record CurrencyRate(string CharCode, string Name, int Nominal, decimal Value);

public class CurrencyRatesClient
{
    private const string BaseUrl = "https://www.cbr.ru/scripts/XML_daily.asp";

    private readonly HttpClient _httpClient;

    public CurrencyRatesClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<CurrencyRate>> GetRatesAsync(DateOnly date)
    {
        // без InvariantCulture "/" в шаблоне заменится на "." и адрес получится другим
        var formattedDate = date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        var requestUrl = $"{BaseUrl}?date_req={formattedDate}";

        Console.WriteLine($"GET {requestUrl}");

        using var response = await _httpClient.GetAsync(requestUrl);
        Console.WriteLine($"Статус ответа: {(int)response.StatusCode} {response.StatusCode}");
        response.EnsureSuccessStatusCode();

        // ЦБ отдаёт windows-1251, поэтому читаем байты и декодируем сами, иначе кириллица ломается
        var bytes = await response.Content.ReadAsByteArrayAsync();
        var xml = Encoding.GetEncoding(1251).GetString(bytes);

        var document = XDocument.Parse(xml);
        var rates = new List<CurrencyRate>();

        foreach (var element in document.Descendants("Valute"))
        {
            var charCode = element.Element("CharCode")?.Value ?? string.Empty;
            var name = element.Element("Name")?.Value ?? string.Empty;
            var nominal = int.Parse(element.Element("Nominal")?.Value ?? "1", CultureInfo.InvariantCulture);

            // в XML дробная часть отделена запятой
            var valueText = (element.Element("Value")?.Value ?? "0").Replace(',', '.');
            var value = decimal.Parse(valueText, CultureInfo.InvariantCulture);

            rates.Add(new CurrencyRate(charCode, name, nominal, value));
        }

        return rates;
    }
}
