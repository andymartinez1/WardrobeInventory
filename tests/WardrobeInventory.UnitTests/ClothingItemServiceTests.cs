using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using WardrobeInventory.Data;
using WardrobeInventory.Models;
using WardrobeInventory.ServiceContracts.DTOs;
using WardrobeInventory.Services;

namespace WardrobeInventory.Tests;

[TestFixture]
public class ClothingItemServiceTests
{
    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<WardrobeDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new WardrobeDbContext(options);
        _service = new ClothingItemService(_context, NullLogger<ClothingItemService>.Instance);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    private WardrobeDbContext _context;
    private ClothingItemService _service;

    [Test]
    public async Task AddClothingItemAsync_ShouldAddItemToDatabase()
    {
        // Arrange
        var request = new AddClothingItemRequest
        {
            Name = "Test Shirt",
            Category = ClothingCategory.Shirts,
            Brand = "Test Brand",
            Color = "Blue"
        };

        // Act
        await _service.AddClothingItemAsync(request);

        // Assert
        var savedItem = await _context.Items.FirstOrDefaultAsync();
        Assert.That(savedItem, Is.Not.Null);
        Assert.That(savedItem.Name, Is.EqualTo("Test Shirt"));
    }

    [Test]
    public async Task GetAllClothingItemsAsync_ShouldReturnAllItems()
    {
        // Arrange
        _context.Items.Add(
            new ClothingItem
            {
                Name = "Item 1",
                Brand = "B1",
                Color = "C1"
            }
        );
        _context.Items.Add(
            new ClothingItem
            {
                Name = "Item 2",
                Brand = "B2",
                Color = "C2"
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var items = await _service.GetAllClothingItemsAsync();

        // Assert
        Assert.That(items.Count, Is.EqualTo(2));
    }

    [Test]
    public async Task GetClothingItemAsync_ShouldReturnCorrectItem()
    {
        // Arrange
        var item = new ClothingItem
        {
            Name = "Find Me",
            Brand = "B1",
            Color = "C1"
        };
        _context.Items.Add(item);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetClothingItemAsync(item.Id);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Name, Is.EqualTo("Find Me"));
    }

    [Test]
    public async Task UpdateClothingItemAsync_ShouldUpdateExistingItem()
    {
        // Arrange
        var item = new ClothingItem
        {
            Name = "Old Name",
            Brand = "B1",
            Color = "C1"
        };
        _context.Items.Add(item);
        await _context.SaveChangesAsync();

        var request = new UpdateClothingItemRequest
        {
            Id = item.Id,
            Name = "New Name",
            Brand = item.Brand,
            Color = item.Color
        };

        // Act
        await _service.UpdateClothingItemAsync(request);

        // Assert
        var updatedItem = await _context.Items.FindAsync(item.Id);
        Assert.That(updatedItem, Is.Not.Null);
        Assert.That(updatedItem.Name, Is.EqualTo("New Name"));
    }

    [Test]
    public async Task DeleteClothingItemAsync_ShouldRemoveItem()
    {
        // Arrange
        var item = new ClothingItem
        {
            Name = "Delete Me",
            Brand = "B1",
            Color = "C1"
        };
        _context.Items.Add(item);
        await _context.SaveChangesAsync();

        // Act
        await _service.DeleteClothingItemAsync(item.Id);

        // Assert
        var result = await _context.Items.FindAsync(item.Id);
        Assert.That(result, Is.Null);
    }

    [Test]
    public void GetClothingCategories_ShouldReturnAllEnumValues()
    {
        // Act
        var categories = _service.GetClothingCategories();

        // Assert
        var enumValues = Enum.GetValues<ClothingCategory>().Select(e => e.ToString()).ToList();
        Assert.That(categories, Is.EquivalentTo(enumValues));
    }

    [Test]
    public async Task GetClothingItemAsync_NonExistentId_ShouldReturnNull()
    {
        // Act
        var result = await _service.GetClothingItemAsync(999);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public void DeleteClothingItemAsync_NonExistentId_ShouldThrowException()
    {
        // Act & Assert
        Assert.ThrowsAsync<KeyNotFoundException>(async () =>
            await _service.DeleteClothingItemAsync(999)
        );
    }

    [Test]
    public async Task GetAllClothingItemsAsync_EmptyDatabase_ShouldReturnEmptyList()
    {
        // Act
        var result = await _service.GetAllClothingItemsAsync();

        // Assert
        Assert.That(result, Is.Empty);
    }
}
