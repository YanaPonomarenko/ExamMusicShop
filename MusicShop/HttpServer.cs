using System.Net;
using System.Text;
using System.Text.Json;
using MusicShop.Entities;

namespace MusicShop.App;

public class HttpServer
{
    private static HttpListener? _listener;
    private static MusicDbContext? _dbContext;

    public static async Task StartAsync(string url = "http://localhost:5000/")
    {
        _listener = new HttpListener();
        _listener.Prefixes.Add(url);
        _listener.Start();

        Console.WriteLine($"HTTP сервер запущено на {url}");

        while (true)
        {
            var context = await _listener.GetContextAsync();
            _ = Task.Run(() => ProcessRequestAsync(context));
        }
    }

    private static async Task ProcessRequestAsync(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;

        string path = request.Url?.AbsolutePath ?? "/";
        string method = request.HttpMethod;

        try
        {
            _dbContext = new MusicDbContext();

            if (path == "/api/records" && method == "GET")
            {
                var records = _dbContext.Records.ToList();
                await SendJsonResponse(response, records);
            }
            else if (path.StartsWith("/api/records/") && method == "GET" && !path.Contains("filter"))
            {
                var id = int.Parse(path.Split('/')[3]);
                var record = await _dbContext.Records.FindAsync(id);
                if (record == null)
                    await SendJsonResponse(response, new { message = "Не знайдено" }, 404);
                else
                    await SendJsonResponse(response, record);
            }
            else if (path == "/api/records" && method == "POST")
            {
                var record = await JsonSerializer.DeserializeAsync<Record>(request.InputStream);
                if (record != null)
                {
                    _dbContext.Records.Add(record);
                    await _dbContext.SaveChangesAsync();
                    await SendJsonResponse(response, record, 201);
                }
            }
            else if (path.StartsWith("/api/records/") && method == "PUT")
            {
                var id = int.Parse(path.Split('/')[3]);
                var input = await JsonSerializer.DeserializeAsync<Record>(request.InputStream);
                var record = await _dbContext.Records.FindAsync(id);

                if (record == null)
                {
                    await SendJsonResponse(response, new { message = "Не знайдено" }, 404);
                }
                else if (input != null)
                {
                    record.Title = input.Title;
                    record.Artist = input.Artist;
                    record.Publisher = input.Publisher;
                    record.TrackCount = input.TrackCount;
                    record.Genre = input.Genre;
                    record.Year = input.Year;
                    record.SalePrice = input.SalePrice;

                    await _dbContext.SaveChangesAsync();
                    await SendJsonResponse(response, record);
                }
            }
            else if (path.StartsWith("/api/records/") && method == "DELETE")
            {
                var id = int.Parse(path.Split('/')[3]);
                var record = await _dbContext.Records.FindAsync(id);

                if (record == null)
                {
                    await SendJsonResponse(response, new { message = "Не знайдено" }, 404);
                }
                else
                {
                    _dbContext.Records.Remove(record);
                    await _dbContext.SaveChangesAsync();
                    await SendJsonResponse(response, new { message = "Видалено", id });
                }
            }
            else if (path == "/api/records" && method == "DELETE")
            {
                var count = _dbContext.Records.Count();
                _dbContext.Records.RemoveRange(_dbContext.Records);
                await _dbContext.SaveChangesAsync();
                await SendJsonResponse(response, new { message = $"Видалено {count} платівок" });
            }
            else if (path == "/api/records/filter" && method == "GET")
            {
                var genre = request.QueryString["genre"]?.ToString() ?? "";
                var artist = request.QueryString["artist"]?.ToString() ?? "";
                var yearStr = request.QueryString["year"]?.ToString() ?? "";

                var query = _dbContext.Records.AsQueryable();

                if (!string.IsNullOrEmpty(genre))
                    query = query.Where(r => r.Genre.Contains(genre));
                if (!string.IsNullOrEmpty(artist))
                    query = query.Where(r => r.Artist.Contains(artist));
                if (!string.IsNullOrEmpty(yearStr) && int.TryParse(yearStr, out int year))
                    query = query.Where(r => r.Year == year);

                var results = query.ToList();
                await SendJsonResponse(response, results);
            }
            else
            {
                response.StatusCode = 404;
                await SendJsonResponse(response, new { message = "Endpoint не знайдено" });
            }
        }
        catch (Exception ex)
        {
            response.StatusCode = 500;
            await SendJsonResponse(response, new { message = "Помилка сервера", error = ex.Message });
        }
        finally
        {
            _dbContext?.Dispose();
            response.Close();
        }
    }

    private static async Task SendJsonResponse(HttpListenerResponse response, object data, int statusCode = 200)
    {
        response.StatusCode = statusCode;
        response.ContentType = "application/json";

        var json = JsonSerializer.Serialize(data);
        var buffer = Encoding.UTF8.GetBytes(json);
        response.ContentLength64 = buffer.Length;

        await response.OutputStream.WriteAsync(buffer);
    }
}