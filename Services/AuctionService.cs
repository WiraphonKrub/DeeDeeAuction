using AuctionApi.Contracts;
using AuctionApi.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AuctionApi.Services;

public class AuctionService
{
    private readonly AppDbContext _db;
    public AuctionService(AppDbContext db) { _db = db; }

    public async Task<List<AuctionListDto>> GetActiveAsync(ListRequest req, CancellationToken ct = default)
    {
        var page = req.Page <= 0 ? 1 : req.Page;
        var size = Math.Clamp(req.PageSize, 1, 100);

        var q = _db.Auctions.AsNoTracking()
            .Where(a => a.Status == AuctionApi.Domain.AuctionStatus.Active && a.EndTime > DateTime.UtcNow);

        q = req.Sort switch
        {
            "endTime.desc" => q.OrderByDescending(a => a.EndTime),
            _ => q.OrderBy(a => a.EndTime)
        };

        return await q.Skip((page - 1) * size).Take(size)
            .Select(a => new AuctionListDto(
                a.Id,
                a.Item.Title!,
                (a.Bids.Max(b => (decimal?)b.Amount) ?? a.StartingPrice),
                a.Currency,
                a.EndTime
            ))
            .ToListAsync(ct);
    }

    public async Task<List<AuctionListDto>> SearchAsync(string q, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(q)) return new();

        // ตัดคำด้วยช่องว่าง -> AND กันทุกคำ
        var terms = q.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        // คิวรีฐาน: (จะค้นหาได้จากชื่อรายการสินค้าแน่นอน: a.Item.Title)
        IQueryable<AuctionApi.Domain.Auction> query = _db.Auctions.AsNoTracking();

        foreach (var term in terms)
        {
            var t = $"%{term}%";
            query = query.Where(a =>
                // ชื่อรายการสินค้า
                EF.Functions.ILike(a.Item.Title!, t)
                // ขยายเผื่อเข้าคำอธิบาย/หมวดหมู่ (ไม่บังคับ ถ้าไม่อยากใช้ให้ลบบรรทัดเหล่านี้ได้)
                || (a.Item.Description != null && EF.Functions.ILike(a.Item.Description, t))
                || EF.Functions.ILike(a.Item.Category.Name, t)
            );
        }

        // เรียงตามจำนวนบิด (นิยม) -> ปรับได้ตามต้องการ
        return await query
            .OrderByDescending(a => a.Bids.Count)
            .Select(a => new AuctionListDto(
                a.Id,
                a.Item.Title!,
                (a.Bids.Max(b => (decimal?)b.Amount) ?? a.StartingPrice),
                a.Currency,
                a.EndTime
            ))
            .ToListAsync(ct);
    }


    public async Task<AuctionDetailDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.Auctions.AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AuctionDetailDto(
                a.Id,
                a.Item.Title!,
                a.Item.Description,
                a.StartingPrice,
                a.BuyoutPrice,
                (a.Bids.Max(b => (decimal?)b.Amount) ?? a.StartingPrice),
                a.Currency,
                a.StartTime,
                a.EndTime,
                a.Status,
                a.Type
            ))
            .SingleOrDefaultAsync(ct);
    }
}
