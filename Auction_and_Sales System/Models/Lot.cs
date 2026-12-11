using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Auction_and_Sales_System.Models;

public enum LotStatus { Pending, Active, Sold, Unsold, Cancelled }

public class Lot
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = "";

    [Required]
    public string Description { get; set; } = "";

    public byte[]? ImageData { get; set; }

    [Precision(18, 2)] public decimal StartPrice { get; set; }
    [Precision(18, 2)] public decimal CurrentPrice { get; set; }
    [Precision(18, 2)] public decimal MinIncrement { get; set; } = 1;
    [Precision(18, 2)] public decimal? BuyNowPrice { get; set; }

    public DateTime StartsAt { get; set; } = DateTime.UtcNow;
    public DateTime EndsAt { get; set; }
    public LotStatus Status { get; set; } = LotStatus.Active;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public int SellerId { get; set; }
    public User Seller { get; set; } = null!;

    public int? WinnerId { get; set; }
    public User? Winner { get; set; }

    public List<Bid> Bids { get; set; } = new();
}