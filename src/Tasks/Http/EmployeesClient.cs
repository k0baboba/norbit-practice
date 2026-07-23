using System.Text;
using System.Text.Json;

namespace HttpTasks;

public class EmployeesClient
{
    private const string BaseUrl = "https://dummy.restapiexample.com/api/v1";

    private readonly HttpClient _httpClient;

    public EmployeesClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> CreateEmployeeAsync(string name, int salary, int age)
    {
        var url = $"{BaseUrl}/create";
        var payload = JsonSerializer.Serialize(new { name, salary, age });

        Console.WriteLine($"POST {url}");
        Console.WriteLine($"Тело запроса: {payload}");

        using var content = new StringContent(payload, Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync(url, content);

        Console.WriteLine($"Статус ответа: {(int)response.StatusCode} {response.StatusCode}");
        return await response.Content.ReadAsStringAsync();
    }

    // сервис часто отвечает 429, поэтому пробуем несколько раз с паузой
    public async Task<string> GetEmployeesAsync(int attempts = 3)
    {
        var url = $"{BaseUrl}/employees";

        for (var attempt = 1; attempt <= attempts; attempt++)
        {
            Console.WriteLine($"GET {url} (попытка {attempt} из {attempts})");

            using var response = await _httpClient.GetAsync(url);
            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Статус ответа: {(int)response.StatusCode} {response.StatusCode}");

            if (response.IsSuccessStatusCode)
            {
                return body;
            }

            if ((int)response.StatusCode == 429 && attempt < attempts)
            {
                var delay = TimeSpan.FromSeconds(5 * attempt);
                Console.WriteLine($"Слишком много запросов, ждём {delay.TotalSeconds:0} с");
                await Task.Delay(delay);
                continue;
            }

            // возвращаем короткое сообщение, а не HTML-страницу с ошибкой
            return $"Сервис вернул {(int)response.StatusCode} {response.StatusCode}.";
        }

        return "Не удалось получить список: сервис недоступен.";
    }
}
