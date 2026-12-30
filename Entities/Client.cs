namespace ClientsCRM.Entities;

public class Client
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = "";
    public string Country { get; set; } = "";
    public string City { get; set; } = "";
    public string Address { get; set; } = "";
    public string Company { get; set; } = "";
    public string LoyaltyTier { get; set; } = "";
    public int OrdersCount { get; set; }
    public double TotalSpent { get; set; }
    public bool IsActive { get; set; }
    public bool SubscribedToNewsletter { get; set; }
    public DateTime RegisteredAt { get; set; }
    public DateTime? LastOrderAt { get; set; }
}