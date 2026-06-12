using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WardrobeInventory.Data;
using WardrobeInventory.Models;
using WardrobeInventory.ServiceContracts;
using WardrobeInventory.ServiceContracts.DTOs;

namespace WardrobeInventory.Services;

public class ClothingItemService : IClothingItemService
{
    private readonly ILogger<ClothingItemService> _logger;

    // Removed the logger field
    private readonly WardrobeDbContext _wardrobeDbContext;

    public ClothingItemService(WardrobeDbContext wardrobeDbContext, ILogger<ClothingItemService> logger)
    {
        _wardrobeDbContext = wardrobeDbContext;
        _logger = logger;
    }

    public async Task<ClothingItemResponse> AddClothingItemAsync(AddClothingItemRequest request)
    {
        var item = MapToEntity(request);

        await _wardrobeDbContext.Items.AddAsync(item);

        try
        {
            await _wardrobeDbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Concurrency conflict while adding clothing item.");
            return MapToResponse(item);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database update failed while adding clothing item.");
            return MapToResponse(item);
        }

        _logger.LogInformation(
            "Clothing item with ID: {id} and Name: {name} added.",
            item.Id,
            item.Name
        );
        return MapToResponse(item);
    }

    public async Task<List<ClothingItemResponse>> GetAllClothingItemsAsync()
    {
        return await _wardrobeDbContext.Items
            .AsNoTracking()
            .Select(item => MapToResponse(item))
            .ToListAsync();
    }

    public async Task<ClothingItemResponse?> GetClothingItemAsync(int id)
    {
        var item = await _wardrobeDbContext.Items.FindAsync(id);

        return item is null ? null : MapToResponse(item);
    }

    public async Task<ClothingItemResponse> UpdateClothingItemAsync(UpdateClothingItemRequest request)
    {
        var item = await _wardrobeDbContext.Items.FindAsync(request.Id)
                   ?? throw new KeyNotFoundException($"Clothing item with ID {request.Id} was not found.");

        ApplyUpdate(item, request);

        _wardrobeDbContext.Items.Update(item);

        try
        {
            await _wardrobeDbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Concurrency conflict while updating clothing item.");
            return MapToResponse(item);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database update failed while updating clothing item.");
            return MapToResponse(item);
        }

        _logger.LogInformation(
            "Clothing item with ID: {id} and Name: {name} updated.",
            item.Id,
            item.Name
        );
        return MapToResponse(item);
    }

    public async Task DeleteClothingItemAsync(int id)
    {
        var item = await _wardrobeDbContext.Items.FindAsync(id)
                   ?? throw new KeyNotFoundException($"Clothing item with ID {id} was not found.");

        _wardrobeDbContext.Items.Remove(item);

        try
        {
            await _wardrobeDbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Concurrency conflict while deleting clothing item.");
            return;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database update failed while deleting clothing item.");
            return;
        }

        _logger.LogInformation(
            "Clothing item with ID: {id} and Name: {name} deleted.",
            item.Id,
            item.Name
        );
    }

    public List<string> GetClothingCategories()
    {
        var Categories = new List<string>();

        foreach (ClothingCategory category in Enum.GetValues(typeof(ClothingCategory)))
            Categories.Add(category.ToString());

        return Categories;
    }

    private static ClothingItem MapToEntity(AddClothingItemRequest request)
    {
        return new ClothingItem
        {
            Name = request.Name,
            Category = request.Category,
            Brand = request.Brand,
            ShirtSize = request.ShirtSize,
            ShoeSize = request.ShoeSize,
            JeansWaist = request.JeansWaist,
            JeansInseam = request.JeansInseam,
            Color = request.Color,
            ImagePath = request.ImagePath
        };
    }

    private static ClothingItemResponse MapToResponse(ClothingItem item)
    {
        return new ClothingItemResponse
        {
            Id = item.Id,
            Name = item.Name,
            Category = item.Category,
            Brand = item.Brand,
            ShirtSize = item.ShirtSize,
            ShoeSize = item.ShoeSize,
            JeansWaist = item.JeansWaist,
            JeansInseam = item.JeansInseam,
            Color = item.Color,
            ImagePath = item.ImagePath
        };
    }

    private static void ApplyUpdate(ClothingItem item, UpdateClothingItemRequest request)
    {
        item.Name = request.Name;
        item.Category = request.Category;
        item.Brand = request.Brand;
        item.ShirtSize = request.ShirtSize;
        item.ShoeSize = request.ShoeSize;
        item.JeansWaist = request.JeansWaist;
        item.JeansInseam = request.JeansInseam;
        item.Color = request.Color;
        item.ImagePath = request.ImagePath;
    }
}