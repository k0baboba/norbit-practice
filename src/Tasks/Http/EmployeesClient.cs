using System.Text;
using System.Text.Json;

namespace HttpTasks;

/// <summary>
/// Клиент публичного API dummy.restapiexample.com для работы с пользователями.
/// </summary>
public class EmployeesClient
{
    private const string BaseUrl = "https://dummy.restapiexample.com/api/v1";
    private const int TooManyRequests = 429;

    private readonly HttpClient _httpClient;

    /// <summary>
    /// Создаёт клиент.
    /// </summary>
    /// <param name="httpClient">HTTP-клиент для выполнения запросов.</param>
    public EmployeesClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Создаёт нового пользователя.
    /// </summary>
    /// <param name="name">Имя пользователя.</param>
    /// <param name="salary">Зарплата.</param>
    /// <param name="age">Возраст.</param>
    /// <returns>Тело ответа сервиса.</returns>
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

    /// <summary>
    /// Возвращает список пользователей.
    /// Сервис часто ограничивает частоту обращений, поэтому запрос повторяется с паузой.
    /// </summary>
    /// <param name="attempts">Количество попыток.</param>
    /// <returns>Тело ответа сервиса или пояснение, почему список получить не удалось.</returns>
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

            if ((int)response.StatusCode == TooManyRequests && attempt < attempts)
            {
                var delay = TimeSpan.FromSeconds(5 * attempt);
                Console.WriteLine($"Сервис ограничил частоту запросов, ожидание {delay.TotalSeconds:0} с.");
                await Task.Delay(delay);
                continue;
            }

            // Возвращается короткое пояснение вместо HTML-страницы с ошибкой.
            return $"Сервис вернул {(int)response.StatusCode} {response.StatusCode}.";
        }

        return "Не удалось получить список: сервис недоступен.";
    }
}
