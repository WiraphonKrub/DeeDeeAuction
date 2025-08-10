using AuctionApi.Domain;

namespace AuctionApi.Contracts;

public record AuctionListDto(Guid Id, string Title, decimal CurrentPrice, string Currency, DateTime EndTime);
public record AuctionDetailDto(Guid Id, string Title, string? Description, decimal StartingPrice, decimal? BuyoutPrice,
                               decimal CurrentPrice, string Currency, DateTime StartTime, DateTime EndTime,
                               AuctionStatus Status, AuctionType Type);
public record CreateBidDto(Guid AuctionId, Guid BidderId, decimal Amount);
public record ListRequest(int Page = 1, int PageSize = 20, string? Sort = null);
