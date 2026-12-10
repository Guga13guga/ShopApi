using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopApi.Models;

[Table("Shops")]
public class ShopModel
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public required string Name { get; set; }

    public string? Address { get; set; }

    public string? ContactPhone { get; set; }

    public List<ProductModel>? Products { get; set; }
}
