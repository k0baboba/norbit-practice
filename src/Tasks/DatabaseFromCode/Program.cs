using System.Text;
using DatabaseFromCode;
using Microsoft.Extensions.Configuration;

Console.OutputEncoding = Encoding.UTF8;

// Адрес сервера СУБД и имя базы берутся из конфига приложения.
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var connectionString = configuration.GetConnectionString("GameLibrary")
    ?? throw new InvalidOperationException("В конфиге не задана строка подключения GameLibrary.");

Console.WriteLine($"Строка подключения из конфига: {connectionString}");

Console.WriteLine();
Console.WriteLine("CRUD через ADO.NET");

var ado = new AdoNetGenreRepository(connectionString);

Console.WriteLine("Жанры до изменений:");
foreach (var genre in ado.ReadAll())
{
    Console.WriteLine($"  {genre}");
}

var adoId = ado.Create("Симулятор");
Console.WriteLine($"Create: добавлен жанр с идентификатором {adoId}");
Console.WriteLine($"Read: {ado.ReadById(adoId)}");

ado.Update(adoId, "Гоночный симулятор");
Console.WriteLine($"Update: {ado.ReadById(adoId)}");

ado.Delete(adoId);
Console.WriteLine($"Delete: запись найдена после удаления — {ado.ReadById(adoId) is not null}");

Console.WriteLine();
Console.WriteLine("CRUD через Entity Framework Core");

var ef = new EfGenreRepository(connectionString);

var efId = ef.Create("Хоррор");
Console.WriteLine($"Create: добавлен жанр с идентификатором {efId}");
Console.WriteLine($"Read: {ef.ReadById(efId)}");

ef.Update(efId, "Психологический хоррор");
Console.WriteLine($"Update: {ef.ReadById(efId)}");

ef.Delete(efId);
Console.WriteLine($"Delete: запись найдена после удаления — {ef.ReadById(efId) is not null}");

Console.WriteLine();
Console.WriteLine("Жанры после всех операций:");
foreach (var genre in ef.ReadAll())
{
    Console.WriteLine($"  {genre}");
}
