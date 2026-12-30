using System.Net;
using System.Text;
using System.Text.Json;
using ClientsCRM;
using ClientsCRM.Caching;
using ClientsCRM.Database;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

await using var dbContext = new AppDbContext();
DbSeeder.Seed(dbContext, 10_000);

var redisConnection = Environment.GetEnvironmentVariable("REDIS_CONNECTION") ?? "localhost:6379";
var httpPrefix = Environment.GetEnvironmentVariable("HTTP_PREFIX") ?? "http://localhost:5000/";

var listener = new HttpListener();

var redis = ConnectionMultiplexer.Connect(redisConnection);
ICacheService cacheService = new RedisCacheService(redis);
Console.WriteLine($"Connected to redis ({redisConnection})!");

listener.Prefixes.Add(httpPrefix);

listener.Start();

Console.WriteLine($"Server started at {httpPrefix}");

while (true)
{
    var context = await listener.GetContextAsync();

    _ = Task.Run(async () =>
    {
        try
        {
            await HandleRequest(context, cacheService);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

            await SendResponse(context.Response, new
            {
                error = "Internal server error"
            }, 500);
        }
    });
}

static async Task HandleRequest(
    HttpListenerContext context,
    ICacheService cacheService)
{
    var request = context.Request;
    var path = request.Url!.AbsolutePath;
    var method = request.HttpMethod;

    using var db = new AppDbContext();

    // GET /api/clients?phone=123456789
    if (method == "GET" && path == "/api/clients")
    {
        var phone = request.QueryString["phone"]?.Trim();

        if (string.IsNullOrWhiteSpace(phone))
        {
            await SendResponse(context.Response, new
            {
                error = "Phone is required"
            }, 400);

            return;
        }

        // 1. Пробуємо взяти клієнта з кешу
        var cachedClient = cacheService.GetClientByPhone(phone);
        if (cachedClient != null)
        {
            Console.WriteLine($"Cache HIT for phone {phone}");
            await SendResponse(context.Response, cachedClient);
            return;
        }

        // 2. Якщо в кеші немає — шукаємо в БД
        var client = await db.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Phone == phone);

        if (client == null)
        {
            await SendResponse(context.Response, new
            {
                error = "Client not found"
            }, 404);

            return;
        }

        // 3. Зберігаємо в кеш
        cacheService.SaveClientByPhone(phone, client);
        Console.WriteLine($"Cache MISS for phone {phone} -> saved to Redis");

        await SendResponse(context.Response, client);
        return;
    }

    // GET /api/analytics
    if (method == "GET" && path == "/api/analytics")
    {
        // Пробуємо аналітику взяти з кешу
        var cachedAnalytics = cacheService.GetAnalytics();

        if (cachedAnalytics != null)
        {
            await SendResponse(context.Response, cachedAnalytics);
            return;
        }

        var clients = await db.Clients
            .AsNoTracking()
            .ToListAsync();

        var analytics = new AnalyticsResult
        {
            TotalClients = clients.Count,
            ActiveClients = clients.Count(c => c.IsActive),
            InactiveClients = clients.Count(c => !c.IsActive),
            NewsletterSubscribers = clients.Count(c => c.SubscribedToNewsletter),
            TotalOrders = clients.Sum(c => c.OrdersCount),
            TotalRevenue = clients.Sum(c => c.TotalSpent),
            AverageOrderValue = clients.Sum(c => c.OrdersCount) == 0
                ? 0
                : clients.Sum(c => c.TotalSpent) / clients.Sum(c => c.OrdersCount),
            ClientsByCountry = clients
                .GroupBy(c => c.Country)
                .ToDictionary(g => g.Key, g => g.Count()),
            ClientsByLoyaltyTier = clients
                .GroupBy(c => c.LoyaltyTier)
                .ToDictionary(g => g.Key, g => g.Count())
        };

        cacheService.SaveAnalytics(analytics);

        await SendResponse(context.Response, analytics);
        return;
    }

    await SendResponse(context.Response, new
    {
        error = "Endpoint not found"
    }, 404);
}

static async Task SendResponse(
    HttpListenerResponse response,
    object data,
    int statusCode = 200)
{
    response.StatusCode = statusCode;
    response.ContentType = "application/json";
    response.ContentEncoding = Encoding.UTF8;

    var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
    {
        WriteIndented = true
    });

    var buffer = Encoding.UTF8.GetBytes(json);

    response.ContentLength64 = buffer.Length;

    await response.OutputStream.WriteAsync(buffer);

    response.Close();
}