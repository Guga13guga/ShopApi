using System.ComponentModel.DataAnnotations;

namespace ShopApi.Dtos;

public class ProductDto
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public required string Name { get; set; }

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Required, MaxLength(3)]
    public string? Currency { get; set; }
}
