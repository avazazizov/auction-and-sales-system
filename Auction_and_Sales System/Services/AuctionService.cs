using Microsoft.EntityFrameworkCore;
using Auction_and_Sales_System.Data;
using Auction_and_Sales_System.Models;

namespace Auction_and_Sales_System.Services;

public static class AuctionService
{
    // Lotu bazada kilidləyir: başqa əməliyyat bu lotu dəyişə bilməz,
    // bizim transaction bitənə qədər gözləyir.
    private static Lot? LockLot(AppDbContext db, int lotId) =>
        db.Lots
          .FromSqlInterpolated($@"SELECT * FROM ""Lots"" WHERE ""Id"" = {lotId} FOR UPDATE")
          .AsEnumerable()
          .FirstOrDefault();

    // ===== Təklif vermək =====
    public static (bool ok, string message) PlaceBid(int lotId, decimal amount)
    {
        var userId = Session.CurrentUser!.Id;
        try
        {
            using var db = new AppDbContext();
            using var tx = db.Database.BeginTransaction();

            var lot = LockLot(db, lotId);
            if (lot == null) return (false, "Lot tapılmadı.");
            if (lot.Status != LotStatus.Active || lot.EndsAt <= DateTime.UtcNow)
                return (false, "Bu hərrac artıq bitib.");
            if (lot.SellerId == userId)
                return (false, "Öz lotunuza təklif verə bilməzsiniz.");

            var topBidderId = db.Bids
                .Where(b => b.LotId == lotId)
                .OrderByDescending(b => b.Amount)
                .Select(b => (int?)b.BidderId)
                .FirstOrDefault();

            if (topBidderId == userId)
                return (false, "Ən yüksək təklif artıq sizindir.");

            decimal minimum = topBidderId == null ? lot.StartPrice : lot.CurrentPrice + lot.MinIncrement;
            if (amount < minimum)
                return (false, $"Minimum təklif {minimum:N2} ₼ olmalıdır.");

            db.Bids.Add(new Bid { LotId = lotId, BidderId = userId, Amount = amount });
            lot.CurrentPrice = amount;

            // Anti-sniping: son 2 dəqiqədə təklif gəlsə, hərrac 2 dəqiqə uzanır
            bool extended = false;
            if (lot.EndsAt - DateTime.UtcNow < TimeSpan.FromMinutes(2))
            {
                lot.EndsAt = lot.EndsAt.AddMinutes(2);
                extended = true;
            }

            db.SaveChanges();
            tx.Commit();
            return (true, extended
                ? "Təklifiniz qəbul olundu. Hərrac 2 dəqiqə uzadıldı."
                : "Təklifiniz qəbul olundu.");
        }
        catch (Exception ex)
        {
            return (false, "Xəta: " + (ex.InnerException?.Message ?? ex.Message));
        }
    }

    // ===== İndi al =====
    public static (bool ok, string message) BuyNow(int lotId)
    {
        var userId = Session.CurrentUser!.Id;
        try
        {
            using var db = new AppDbContext();
            using var tx = db.Database.BeginTransaction();

            var lot = LockLot(db, lotId);
            if (lot == null) return (false, "Lot tapılmadı.");
            if (lot.Status != LotStatus.Active || lot.EndsAt <= DateTime.UtcNow)
                return (false, "Bu hərrac artıq bitib.");
            if (lot.SellerId == userId)
                return (false, "Öz lotunuzu ala bilməzsiniz.");
            if (lot.BuyNowPrice is not decimal price || lot.CurrentPrice >= price)
                return (false, "Bu lot üçün \"İndi al\" mümkün deyil.");

            lot.Status = LotStatus.Sold;
            lot.WinnerId = userId;
            lot.CurrentPrice = price;
            lot.EndsAt = DateTime.UtcNow;
            db.Orders.Add(new Order { LotId = lotId, BuyerId = userId, FinalPrice = price, IsBuyNow = true });

            db.SaveChanges();
            tx.Commit();
            return (true, $"Təbriklər! Lotu {price:N2} ₼-ə aldınız.");
        }
        catch (Exception ex)
        {
            return (false, "Xəta: " + (ex.InnerException?.Message ?? ex.Message));
        }
    }

    // ===== Vaxtı bitən hərracları bağlamaq =====
    public static int CloseExpired()
    {
        using var db = new AppDbContext();
        var now = DateTime.UtcNow;
        var expired = db.Lots
            .Include(l => l.Bids)
            .Where(l => l.Status == LotStatus.Active && l.EndsAt <= now)
            .ToList();

        foreach (var lot in expired)
        {
            var top = lot.Bids.OrderByDescending(b => b.Amount).FirstOrDefault();
            if (top == null)
            {
                lot.Status = LotStatus.Unsold;
                continue;
            }
            lot.Status = LotStatus.Sold;
            lot.WinnerId = top.BidderId;
            db.Orders.Add(new Order { LotId = lot.Id, BuyerId = top.BidderId, FinalPrice = top.Amount });
        }

        db.SaveChanges();
        return expired.Count;
    }
}