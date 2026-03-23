using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models;

[Table("foods")]
public class Food
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; }

    [Column("price")]
    public int Price { get; set; }
}