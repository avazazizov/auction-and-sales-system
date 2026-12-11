using Microsoft.VisualBasic.Logging;
using System.ComponentModel.DataAnnotations;

namespace Auction_and_Sales_System.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = "";

    public List<Lot> Lots { get; set; } = new();
}