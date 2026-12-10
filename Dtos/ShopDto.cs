using System.ComponentModel.DataAnnotations;

namespace ShopApi.Dtos;

public class ShopDto
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public required string Name { get; set; }

    public string? Address { get; set; }

    public string? ContactPhone { get; set; }
}
