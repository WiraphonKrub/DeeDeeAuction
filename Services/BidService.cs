using AuctionApi.Contracts;
using AuctionApi.Domain;
using AuctionApi.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AuctionApi.Services;

public class BidService
{
    private readonly AppDbContext _db;
    public BidService(AppDbContext db){ _db=db; }

    public async Task<(bool ok, string? error)> PlaceBidAsync(CreateBidDto dto, CancellationToken ct = default)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var a = await _db.Auctions.Include(x=>x.Bids).SingleOrDefaultAsync(x=>x.Id==dto.AuctionId, ct);
            if (a is null) return (false, "Auction not found");
            if (a.Status != AuctionStatus.Active || a.EndTime <= DateTime.UtcNow) return (false, "Auction ended");
            if (!await _db.Users.AnyAsync(u => u.Id == dto.BidderId, ct)) return (false, "Bidder not found");

            var current = a.Bids.Max(b => (decimal?)b.Amount) ?? a.StartingPrice;
            if (dto.Amount < current + a.BidIncrement) return (false, $"Bid must be >= {current + a.BidIncrement}");

            _db.Bids.Add(new Bid{ Id=Guid.NewGuid(), AuctionId=a.Id, BidderId=dto.BidderId, Amount=dto.Amount });
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return (true, null);
        }
        catch (DbUpdateConcurrencyException)
        {
            await tx.RollbackAsync(ct);
            return (false, "Race detected, please retry");
        }
    }
}
