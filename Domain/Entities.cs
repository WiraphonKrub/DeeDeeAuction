using System.ComponentModel.DataAnnotations.Schema;

namespace AuctionApi.Domain;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Bid> Bids { get; set; } = new List<Bid>();
    public ICollection<Item> Items { get; set; } = new List<Item>();
}

public class Category { public Guid Id { get; set; } public string Name { get; set; } = default!; }

public class Item
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public ItemCondition Condition { get; set; } = ItemCondition.Used;
    public Guid SellerId { get; set; }
    public User Seller { get; set; } = default!;
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = default!;
}

public class Auction
{
    public Guid Id { get; set; }
    public Guid ItemId { get; set; }
    public Item Item { get; set; } = default!;
    public AuctionType Type { get; set; } = AuctionType.English;
    public AuctionStatus Status { get; set; } = AuctionStatus.Draft;
    [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "numeric(18,2)")] public decimal StartingPrice { get; set; }
    [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "numeric(18,2)")] public decimal? BuyoutPrice { get; set; }
    [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "numeric(18,2)")] public decimal BidIncrement { get; set; } = 10m;
    public string Currency { get; set; } = "THB";
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public ICollection<Bid> Bids { get; set; } = new List<Bid>();
    public byte[] RowVersion { get; set; } = [];

}

public class Bid
{
    public Guid Id { get; set; }
    public Guid AuctionId { get; set; }
    public Auction Auction { get; set; } = default!;
    public Guid BidderId { get; set; }
    public User Bidder { get; set; } = default!;
    [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "numeric(18,2)")] public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
