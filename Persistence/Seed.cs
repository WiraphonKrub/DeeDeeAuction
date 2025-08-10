using AuctionApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace AuctionApi.Persistence;

public static class Seed
{
    public static async Task RunAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync()) return;

        var u1 = new User { Id = Guid.NewGuid(), Email = "seller@demo.local" };
        var u2 = new User { Id = Guid.NewGuid(), Email = "buyer@demo.local" };
        var cat = new Category { Id = Guid.NewGuid(), Name = "Electronics" };
        var item = new Item { Id = Guid.NewGuid(), Title = "Vintage Camera", Seller = u1, Category = cat, Condition = ItemCondition.Used };
        var auction = new Auction {
            Id = Guid.NewGuid(), Item = item, Status = AuctionStatus.Active, StartingPrice = 1000m, BidIncrement = 50m,
            StartTime = DateTime.UtcNow.AddMinutes(-10), EndTime = DateTime.UtcNow.AddHours(1), Currency="THB"
        };

        db.AddRange(u1, u2, cat, item, auction);
        await db.SaveChangesAsync();
    }
}
