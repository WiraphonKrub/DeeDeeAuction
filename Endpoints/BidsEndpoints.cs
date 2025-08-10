using AuctionApi.Contracts;
using AuctionApi.Services;

namespace Microsoft.AspNetCore.Builder;

public static class BidsEndpoints
{
    public static RouteGroupBuilder MapBidsEndpoints(this RouteGroupBuilder g)
    {
        g.MapPost("/", async (BidService svc, CreateBidDto dto, CancellationToken ct) =>
        {
            if (dto.Amount <= 0) return Results.BadRequest(new { error = "amount must be > 0" });
            var r = await svc.PlaceBidAsync(dto, ct);
            return r.ok ? Results.Ok(new { ok = true }) : Results.BadRequest(new { error = r.error });
        });
        return g;
    }
}
