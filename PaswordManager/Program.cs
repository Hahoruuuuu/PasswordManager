using System.Net.Http.Json;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.Title = "Менеджер паролей";

const string BASE_URL = "http://localhost:5021"; 
var client = new HttpClient();

await Task.Delay(2000); 

while (true)
{
    Console.Clear();
    Console.WriteLine("=== МЕНЕДЖЕР ПАРОЛЕЙ ===");
    Console.WriteLine("1. Показать все записи");
    Console.WriteLine("2. Добавить запись");
    Console.WriteLine("3. Показать пароль");
    Console.WriteLine("4. Удалить запись");
    Console.WriteLine("5. Выход");
    Console.Write("Выберите действие: ");

    switch (Console.ReadLine())
    {
        case "1": await ShowAll(); break;
        case "2": await Add(); break;
        case "3": await ShowPass(); break;
        case "4": await Delete(); break;
        case "5": return;
        default: Console.WriteLine("Неверный ввод."); Console.ReadLine(); break;
    }
}

async Task ShowAll()
{
    Console.Clear();
    Console.WriteLine("=== СПИСОК ЗАПИСЕЙ ===");
    try
    {
        var list = await client.GetFromJsonAsync<List<SafeEntry>>($"{BASE_URL}/api/passwords");
        if (list is null || list.Count == 0) Console.WriteLine("Записей нет.");
        else foreach (var e in list)
            Console.WriteLine($"[{e.Id}] {e.Site} | {e.Login} | {e.Password}");
    }
    catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
    Console.WriteLine("\nEnter..."); Console.ReadLine();
}

async Task Add()
{
    Console.Clear();
    Console.WriteLine("=== ДОБАВЛЕНИЕ ===");
    Console.Write("Сайт: "); string site = Console.ReadLine() ?? "";
    Console.Write("Логин: "); string login = Console.ReadLine() ?? "";
    Console.Write("Пароль: "); string password = Console.ReadLine() ?? "";
    try
    {
        var r = await client.PostAsJsonAsync($"{BASE_URL}/api/passwords",
            new { Site = site, Login = login, Password = password });
        Console.WriteLine(r.IsSuccessStatusCode ? "Запись добавлена." : $"Ошибка: {r.StatusCode}");
    }
    catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
    Console.WriteLine("\nEnter..."); Console.ReadLine();
}

async Task ShowPass()
{
    Console.Clear();
    Console.WriteLine("=== ПРОСМОТР ПАРОЛЯ ===");
    Console.Write("ID: "); if (!int.TryParse(Console.ReadLine(), out int id)) return;
    Console.Write("Мастер-пароль: "); string m = Console.ReadLine() ?? "";
    try
    {
        var r = await client.GetAsync($"{BASE_URL}/api/passwords/{id}?masterPassword={m}");
        if ((int)r.StatusCode == 403) Console.WriteLine("Неверный мастер-пароль.");
        else if (r.IsSuccessStatusCode)
        {
            var e = await r.Content.ReadFromJsonAsync<FullEntry>();
            Console.WriteLine($"\nСайт:   {e?.Site}");
            Console.WriteLine($"Логин:  {e?.Login}");
            Console.WriteLine($"Пароль: {e?.Password}");
        }
        else Console.WriteLine("Запись не найдена.");
    }
    catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
    Console.WriteLine("\nEnter..."); Console.ReadLine();
}

async Task Delete()
{
    Console.Clear();
    Console.WriteLine("=== УДАЛЕНИЕ ===");
    Console.Write("ID: "); if (!int.TryParse(Console.ReadLine(), out int id)) return;
    Console.Write("Мастер-пароль: "); string m = Console.ReadLine() ?? "";
    try
    {
        var r = await client.DeleteAsync($"{BASE_URL}/api/passwords/{id}?masterPassword={m}");
        if ((int)r.StatusCode == 403) Console.WriteLine("Неверный мастер-пароль.");
        else if (r.IsSuccessStatusCode) Console.WriteLine("Запись удалена.");
        else Console.WriteLine("Запись не найдена.");
    }
    catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
    Console.WriteLine("\nEnter..."); Console.ReadLine();
}

public class SafeEntry
{
    public int Id { get; set; }
    public string Site { get; set; } = "";
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
}

public class FullEntry
{
    public int Id { get; set; }
    public string Site { get; set; } = "";
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
}