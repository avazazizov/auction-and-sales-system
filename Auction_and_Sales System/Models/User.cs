using System.ComponentModel.DataAnnotations;

namespace Auction_and_Sales_System.Models;

public class User
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Username { get; set; } = "";

    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Required, StringLength(100)]
    public string Email { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    public string Role { get; set; } = "User";   // "User" və ya "Admin"

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}