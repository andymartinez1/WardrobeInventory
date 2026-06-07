using System.ComponentModel.DataAnnotations;
using WardrobeInventory.Models;

namespace WardrobeInventory.ServiceContracts.DTOs;

public class UpdateClothingItemRequest
{
    [Required]
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public ClothingCategory Category { get; set; }

    [Required]
    [MaxLength(30)]
    public string Brand { get; set; } = string.Empty;

    public ShirtSize? ShirtSize { get; set; }

    public decimal? ShoeSize { get; set; }

    public int? JeansWaist { get; set; }

    public int? JeansInseam { get; set; }

    [Required]
    [MaxLength(20)]
    public string Color { get; set; } = string.Empty;

    public string? ImagePath { get; set; }
}