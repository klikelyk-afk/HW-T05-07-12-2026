using ClientsCRM.Entities;

namespace ClientsCRM.Caching;

public class MyCacheService : ICacheService
{
    private static AnalyticsResult? analytics;
    private static readonly Dictionary<string, Client> ClientsByPhone = new();

    public void SaveAnalytics(AnalyticsResult analyticsResult)
    {
        analytics = analyticsResult;
    }

    public AnalyticsResult? GetAnalytics()
    {
        return analytics;
    }

    public void SaveClientByPhone(string phone, Client client, TimeSpan? ttl = null)
    {
        ClientsByPhone[phone] = client;
    }

    public Client? GetClientByPhone(string phone)
    {
        return ClientsByPhone.TryGetValue(phone, out var client) ? client : null;
    }
}