using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopApi.Models;

[Table("Products")]
public class ProductModel
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public required string Name { get; set; }

    public decimal Price { get; set; }

    public string? InternalNote { get; set; }

    [StringLength(3)]
    public string? Currency { get; set; }

    [ForeignKey("Shop")]
    public int? ShopId { get; set; }

    public ShopModel Shop { get; set; }
}
