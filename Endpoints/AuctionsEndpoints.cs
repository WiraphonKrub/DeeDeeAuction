using AuctionApi.Contracts;
using AuctionApi.Services;

namespace Microsoft.AspNetCore.Builder;

public static class AuctionsEndpoints
{
    public static RouteGroupBuilder MapAuctionsEndpoints(this RouteGroupBuilder g)
    {
        g.MapGet("/", async (AuctionService svc, int page, int pageSize, string? sort, CancellationToken ct) =>
        {
            var req = new ListRequest(page == 0 ? 1 : page, pageSize == 0 ? 20 : pageSize, sort);
            var res = await svc.GetActiveAsync(req, ct);
            return Results.Ok(res);
        });

        g.MapGet("/search", async (AuctionService svc, string q, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(q)) return Results.BadRequest(new { error = "q is required" });
            var res = await svc.SearchAsync(q, ct);
            return Results.Ok(res);
        });

        g.MapGet("/{id:guid}", async (AuctionService svc, Guid id, CancellationToken ct) =>
        {
            var dto = await svc.GetByIdAsync(id, ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        return g;
    }
}
