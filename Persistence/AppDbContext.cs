using Microsoft.EntityFrameworkCore;
using AuctionApi.Domain;

namespace AuctionApi.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Auction> Auctions => Set<Auction>();
    public DbSet<Bid> Bids => Set<Bid>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(u => u.Email).IsUnique();
        b.Entity<Auction>().HasIndex(a => new { a.Status, a.EndTime });
        b.Entity<Bid>().HasIndex(bd => new { bd.AuctionId, bd.CreatedAt });
        b.Entity<Auction>().UseXminAsConcurrencyToken();



        b.Entity<Auction>()
            .HasOne(a => a.Item)
            .WithMany()
            .HasForeignKey(a => a.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<Bid>()
            .HasOne(bi => bi.Auction)
            .WithMany(a => a.Bids)
            .HasForeignKey(bi => bi.AuctionId);

        b.Entity<Bid>()
            .HasOne(bi => bi.Bidder)
            .WithMany(u => u.Bids)
            .HasForeignKey(bi => bi.BidderId);
    }
}
