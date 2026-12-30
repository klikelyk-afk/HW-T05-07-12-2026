using Bogus;
using ClientsCRM.Entities;

namespace ClientsCRM.Database;

public static class DbSeeder
{
    private const int BatchSize = 10_000;
    private static readonly string[] Tiers = ["Bronze", "Silver", "Gold", "Platinum"];
    private static readonly string[] Domains = ["gmail.com", "ukr.net", "i.ua", "outlook.com", "meta.ua"];
    private static readonly string[] OperatorCodes = ["50", "63", "66", "67", "68", "93", "95", "96", "97", "98", "99"];

    public static void Seed(AppDbContext db, int total = 1_000_000)
    {
        db.Database.EnsureCreated();
        if (db.Clients.Any())
        {
            Console.WriteLine("Seed skipped: Customers not empty.");
            return;
        }

        Console.WriteLine($"Seeding {total:N0} customers...");
        db.ChangeTracker.AutoDetectChangesEnabled = false;

        long index = 0;
        var now = DateTime.UtcNow;

        var faker = new Faker<Client>("uk")
            .UseSeed(12345)
            .RuleFor(c => c.Gender, f => f.PickRandom("Male", "Female"))
            .RuleFor(c => c.FirstName, (f, c) => f.Name.FirstName(c.Gender == "Male" ? Bogus.DataSets.Name.Gender.Male : Bogus.DataSets.Name.Gender.Female))
            .RuleFor(c => c.LastName, (f, c) => f.Name.LastName(c.Gender == "Male" ? Bogus.DataSets.Name.Gender.Male : Bogus.DataSets.Name.Gender.Female))
            .RuleFor(c => c.Email, f => f.Random.AlphaNumeric(5).ToLower() + f.Random.Number(1, 9999) + "@" + f.PickRandom(Domains))
            .RuleFor(c => c.Phone, _ => MakePhone(index++))
            .RuleFor(c => c.DateOfBirth, f => f.Date.Between(now.AddYears(-80), now.AddYears(-18)).Date)
            .RuleFor(c => c.Country, f => f.PickRandom("Україна", "Польща", "Німеччина", "Чехія", "Литва", "Словаччина"))
            .RuleFor(c => c.City, f => f.Address.City())
            .RuleFor(c => c.Address, f => f.Address.StreetAddress())
            .RuleFor(c => c.Company, f => f.Company.CompanyName())
            .RuleFor(c => c.RegisteredAt, f => f.Date.Between(now.AddYears(-6), now))
            .RuleFor(c => c.IsActive, f => f.Random.Bool(0.8f))
            .RuleFor(c => c.SubscribedToNewsletter, f => f.Random.Bool(0.4f))
            .RuleFor(c => c.OrdersCount, f => f.Random.WeightedRandom(new[] { 0, f.Random.Int(1, 5), f.Random.Int(6, 30), f.Random.Int(31, 200) }, [0.2f, 0.5f, 0.25f, 0.05f]))
            .RuleFor(c => c.TotalSpent, (f, c) => Math.Round(c.OrdersCount * f.Random.Double(150, 2500), 2))
            .RuleFor(c => c.LastOrderAt, (f, c) => c.OrdersCount == 0 ? null : f.Date.Between(c.RegisteredAt, now))
            .RuleFor(c => c.LoyaltyTier, (f, c) => c.TotalSpent switch
            {
                >= 100_000 => Tiers[3],
                >= 20_000 => Tiers[2],
                >= 3_000 => Tiers[1],
                _ => Tiers[0],
            });

        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int done = 0; done < total; done += BatchSize)
        {
            var batch = faker.Generate(Math.Min(BatchSize, total - done));
            db.Clients.AddRange(batch);
            db.SaveChanges();
            db.ChangeTracker.Clear();
            if ((done + BatchSize) % 100_000 == 0)
                Console.WriteLine($"  {done + BatchSize:N0} / {total:N0}  ({sw.Elapsed.TotalSeconds:F0}s)");
        }
        Console.WriteLine($"Seed done in {sw.Elapsed.TotalSeconds:F0}s.");
    }

    private static string MakePhone(long i)
    {
        var code = OperatorCodes[(int)(i % OperatorCodes.Length)];
        var num = (i * 7919L) % 10_000_000L;
        return $"380{code}{num:D7}";
    }
}