using Auction_and_Sales_System.Data;
using Auction_and_Sales_System.Models;

namespace Auction_and_Sales_System.Services;

public static class AuthService
{
    public static User? Login(string username, string password)
    {
        using var db = new AppDbContext();
        var user = db.Users.FirstOrDefault(u => u.Username == username);
        if (user == null) return null;
        return PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
    }

    public static (bool ok, string message) Register(string username, string fullName, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
            return (false, "Bütün xanaları doldurun.");
        if (password.Length < 6)
            return (false, "Parol ən azı 6 simvol olmalıdır.");

        using var db = new AppDbContext();
        if (db.Users.Any(u => u.Username == username))
            return (false, "Bu istifadəçi adı artıq mövcuddur.");

        db.Users.Add(new User
        {
            Username = username.Trim(),
            FullName = fullName.Trim(),
            Email = email.Trim(),
            PasswordHash = PasswordHasher.Hash(password)
        });
        db.SaveChanges();
        return (true, "Qeydiyyat uğurla tamamlandı!");
    }

    public static void EnsureAdmin()
    {
        using var db = new AppDbContext();
        if (!db.Users.Any(u => u.Role == "Admin"))
        {
            db.Users.Add(new User
            {
                Username = "admin",
                FullName = "Administrator",
                Email = "admin@auction.az",
                Role = "Admin",
                PasswordHash = PasswordHasher.Hash("admin123")
            });
            db.SaveChanges();
        }
    }
}