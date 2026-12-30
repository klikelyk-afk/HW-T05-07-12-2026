using ClientsCRM.Entities;

namespace ClientsCRM.Caching;

public interface ICacheService
{
    void SaveAnalytics(AnalyticsResult analyticsResult);
    AnalyticsResult? GetAnalytics();

    void SaveClientByPhone(string phone, Client client, TimeSpan? ttl = null);
    Client? GetClientByPhone(string phone);
}