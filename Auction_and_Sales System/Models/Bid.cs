using Microsoft.EntityFrameworkCore;

namespace Auction_and_Sales_System.Models;

public class Bid
{
    public int Id { get; set; }

    public int LotId { get; set; }
    public Lot Lot { get; set; } = null!;

    public int BidderId { get; set; }
    public User Bidder { get; set; } = null!;

    [Precision(18, 2)] public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}