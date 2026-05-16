using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MusicShop.Entities;

namespace MusicShop.App;

public class Program
{
    static void Main(string[] args)
    {
        Task.Run(() => HttpServer.StartAsync());

        using var context = new MusicDbContext();

        if (context.Database.CanConnect())
        {
            Console.WriteLine("Підключення до БД встановлено");
            Console.WriteLine("HTTP сервер: http://localhost:5000");

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\nМузичний магазин");
                Console.WriteLine("1. Додати платівку");
                Console.WriteLine("2. Показати всі платівки");
                Console.WriteLine("3. Пошук платівок");
                Console.WriteLine("4. Видалити платівку");
                Console.WriteLine("5. Вийти");
                Console.Write("Оберіть опцію: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddRecord(context);
                        break;
                    case "2":
                        ShowRecords(context);
                        break;
                    case "3":
                        SearchRecords(context);
                        break;
                    case "4":
                        DeleteRecord(context);
                        break;
                    case "5":
                        isRunning = false;
                        Console.WriteLine("Кінець програми");
                        break;
                    default:
                        Console.WriteLine("Невірний вибір");
                        break;
                }
            }
        }
        else
        {
            Console.WriteLine("Не вдалось підключитись до БД");
        }
    }

    static void AddRecord(MusicDbContext context)
    {
        var record = new Record();

        record.ReservedForCustomer = "";

        Console.Write("Назва платівки: ");
        record.Title = Console.ReadLine();

        Console.Write("Виконавець: ");
        record.Artist = Console.ReadLine();

        Console.Write("Видавництво: ");
        record.Publisher = Console.ReadLine();

        Console.Write("Кількість треків: ");
        record.TrackCount = int.Parse(Console.ReadLine());

        Console.Write("Жанр: ");
        record.Genre = Console.ReadLine();

        Console.Write("Рік виходу: ");
        record.Year = int.Parse(Console.ReadLine());

        Console.Write("Ціна продажу: ");
        record.SalePrice = Convert.ToDecimal(Console.ReadLine());

        context.Records.Add(record);
        context.SaveChanges();

        Console.WriteLine("Платівку додано");
    }

    static void ShowRecords(MusicDbContext context)
    {
        var records = context.Records.ToList();

        if (records.Count == 0)
        {
            Console.WriteLine("Платівок немає");
            return;
        }

        foreach (var record in records)
        {
            Console.WriteLine($"{record.Id}. {record.Title} - {record.Artist} | {record.Genre} | {record.Year} | {record.SalePrice} ");
        }
    }

    static void SearchRecords(MusicDbContext context)
    {
        Console.Write("Введіть для пошуку: ");
        string searchText = Console.ReadLine();

        var results = context.Records
            .Where(r => r.Title.Contains(searchText) || r.Artist.Contains(searchText))
            .ToList();

        if (results.Count == 0)
        {
            Console.WriteLine("Нічого не знайдено");
        }
        else
        {
            foreach (var record in results)
            {
                Console.WriteLine($"{record.Id}. {record.Title} - {record.Artist}");
            }
        }
    }

    static void DeleteRecord(MusicDbContext context)
    {
        Console.Write("Введіть ID платівки: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var record = context.Records.Find(id);

            if (record != null)
            {
                context.Records.Remove(record);
                context.SaveChanges();
                Console.WriteLine("Платівку видалено");
            }
            else
            {
                Console.WriteLine("Платівку не знайдено");
            }
        }
        else
        {
            Console.WriteLine("Некоректний ID");
        }
    }
}