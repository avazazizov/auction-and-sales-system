using Auction_and_Sales_System.Models;

namespace Auction_and_Sales_System.Services;

public static class Session
{
    public static User? CurrentUser { get; set; }
    public static bool IsAdmin => CurrentUser?.Role == "Admin";
}