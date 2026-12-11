using Microsoft.EntityFrameworkCore;
using Auction_and_Sales_System.Models;

namespace Auction_and_Sales_System.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Lot> Lots => Set<Lot>();
    public DbSet<Bid> Bids => Set<Bid>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseNpgsql("Host=localhost;Port=5432;Database=auctiondb;Username=postgres;Password=1234");
    }

    protected override void OnModelCreating(ModelBuilder b)
    {
        // İstifadəçi adı təkrarlanmasın
        b.Entity<User>().HasIndex(u => u.Username).IsUnique();

        // Lot → Satıcı və Qalib əlaqələri
        b.Entity<Lot>().HasOne(l => l.Seller).WithMany()
            .HasForeignKey(l => l.SellerId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Lot>().HasOne(l => l.Winner).WithMany()
            .HasForeignKey(l => l.WinnerId).OnDelete(DeleteBehavior.SetNull);

        // Təklif → Təklif verən
        b.Entity<Bid>().HasOne(x => x.Bidder).WithMany()
            .HasForeignKey(x => x.BidderId).OnDelete(DeleteBehavior.Restrict);

        // Sifariş → Alıcı
        b.Entity<Order>().HasOne(o => o.Buyer).WithMany()
            .HasForeignKey(o => o.BuyerId).OnDelete(DeleteBehavior.Restrict);

        // Başlanğıc kateqoriyalar
        b.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Elektronika" },
            new Category { Id = 2, Name = "Avtomobil" },
            new Category { Id = 3, Name = "Antikvar" },
            new Category { Id = 4, Name = "Geyim" },
            new Category { Id = 5, Name = "Ev əşyaları" });
    }
}