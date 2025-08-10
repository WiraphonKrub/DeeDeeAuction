using AuctionApi.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Microsoft.AspNetCore.Builder;

public static class DevEndpoints
{
    public static RouteGroupBuilder MapDevEndpoints(this RouteGroupBuilder g)
    {
        g.MapPost("/seed", async (AppDbContext db) =>
        {
            // ถ้ามีอยู่แล้ว ไม่ทำซ้ำ
            var buyer = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == "buyer@demo.local");
            var seller = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == "seller@demo.local");

            if (seller is null || buyer is null)
            {
                seller = new AuctionApi.Domain.User { Id = Guid.NewGuid(), Email = "seller@demo.local" };
                buyer = new AuctionApi.Domain.User { Id = Guid.NewGuid(), Email = "buyer@demo.local" };
                db.AddRange(seller, buyer);
            }

            var cat = await db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Name == "Electronics")
                      ?? new AuctionApi.Domain.Category { Id = Guid.NewGuid(), Name = "Electronics" };
            db.Attach(cat).State = cat.Id == default ? Microsoft.EntityFrameworkCore.EntityState.Added : Microsoft.EntityFrameworkCore.EntityState.Unchanged;

            var item = new AuctionApi.Domain.Item
            {
                Id = Guid.NewGuid(),
                Title = "Vintage Camera",
                Description = "demo item",
                Condition = AuctionApi.Domain.ItemCondition.Used,
                SellerId = seller.Id,
                CategoryId = cat.Id
            };
            db.Items.Add(item);

            var auc = new AuctionApi.Domain.Auction
            {
                Id = Guid.NewGuid(),
                ItemId = item.Id,
                Type = AuctionApi.Domain.AuctionType.English,
                Status = AuctionApi.Domain.AuctionStatus.Active,
                StartingPrice = 1000,
                BidIncrement = 50,
                Currency = "THB",
                StartTime = DateTime.UtcNow.AddMinutes(-10),
                EndTime = DateTime.UtcNow.AddHours(2)
            };
            db.Auctions.Add(auc);

            await db.SaveChangesAsync();

            return Results.Ok(new
            {
                auctionId = auc.Id,
                sellerId = seller.Id,
                buyerId = buyer.Id,
                nextMinimum = 1000 + 50
            });
        });

        return g;
    }
}
