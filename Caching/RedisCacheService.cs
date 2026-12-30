using System.Text.Json;
using ClientsCRM.Entities;
using StackExchange.Redis;

namespace ClientsCRM.Caching;

public class RedisCacheService : ICacheService
{
    private readonly IDatabase _database;
    private const string AnalyticsKey = "analytics";
    private const string ClientPhonePrefix = "client:phone:";

    public RedisCacheService(ConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }

    public void SaveAnalytics(AnalyticsResult analyticsResult)
    {
        var json = JsonSerializer.Serialize(analyticsResult);
        _database.StringSet(AnalyticsKey, json, TimeSpan.FromMinutes(5));
    }

    public AnalyticsResult? GetAnalytics()
    {
        var json = _database.StringGet(AnalyticsKey);
        if (json.IsNullOrEmpty)
            return null;

        return JsonSerializer.Deserialize<AnalyticsResult>(json.ToString());
    }

    public void SaveClientByPhone(string phone, Client client, TimeSpan? ttl = null)
    {
        var json = JsonSerializer.Serialize(client);
        _database.StringSet($"{ClientPhonePrefix}{phone}", json, ttl ?? TimeSpan.FromMinutes(10));
    }

    public Client? GetClientByPhone(string phone)
    {
        var json = _database.StringGet($"{ClientPhonePrefix}{phone}");
        if (json.IsNullOrEmpty)
            return null;

        return JsonSerializer.Deserialize<Client>(json.ToString());
    }
}