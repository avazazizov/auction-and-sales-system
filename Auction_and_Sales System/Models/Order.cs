using Microsoft.EntityFrameworkCore;

namespace Auction_and_Sales_System.Models;

public class Order
{
    public int Id { get; set; }

    public int LotId { get; set; }
    public Lot Lot { get; set; } = null!;

    public int BuyerId { get; set; }
    public User Buyer { get; set; } = null!;

    [Precision(18, 2)] public decimal FinalPrice { get; set; }

    public bool IsBuyNow { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}