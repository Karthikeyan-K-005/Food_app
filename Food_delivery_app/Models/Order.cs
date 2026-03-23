using System.ComponentModel.DataAnnotations.Schema;
using Backend.Models;   

namespace Backend.Models;

[Table("orders")]
public class Order
{
    [Column("id")]
    public int Id { get; set; }

    [Column("customerid")]
    public int CustomerId { get; set; }

    [Column("foodid")]
    public int FoodId { get; set; }

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("status")]
    public string Status { get; set; } = "Pending";

    [ForeignKey("CustomerId")]
    public User Customer { get; set; }

    [ForeignKey("FoodId")]
    public Food Food { get; set; }
}