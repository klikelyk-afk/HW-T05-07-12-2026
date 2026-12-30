namespace ClientsCRM;

public class AnalyticsResult
{
    public int TotalClients { get; set; }
    public int ActiveClients { get; set; }
    public int InactiveClients { get; set; }

    public int NewsletterSubscribers { get; set; }

    public int TotalOrders { get; set; }
    public double TotalRevenue { get; set; }
    public double AverageOrderValue { get; set; }

    public Dictionary<string, int> ClientsByCountry { get; set; } = new();
    public Dictionary<string, int> ClientsByLoyaltyTier { get; set; } = new();
}