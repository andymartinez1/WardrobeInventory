using WardrobeInventory.Models;

namespace WardrobeInventory.ServiceContracts.DTOs;

public class ClothingItemResponse
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public ClothingCategory Category { get; set; }
    
    public string Brand { get; set; } = string.Empty;
    
    public ShirtSize? ShirtSize { get; set; }
    
    public decimal? ShoeSize { get; set; }
    
    public int? JeansWaist { get; set; }
    
    public int? JeansInseam { get; set; }
    
    public string Color { get; set; } = string.Empty;
    
    public string? ImagePath { get; set; }
}