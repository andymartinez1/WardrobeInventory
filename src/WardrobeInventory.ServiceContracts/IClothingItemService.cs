using WardrobeInventory.ServiceContracts.DTOs;

namespace WardrobeInventory.ServiceContracts;

public interface IClothingItemService
{
    public Task<ClothingItemResponse> AddClothingItemAsync(AddClothingItemRequest request);

    public Task<List<ClothingItemResponse>> GetAllClothingItemsAsync();

    public Task<ClothingItemResponse?> GetClothingItemAsync(int id);

    public Task<ClothingItemResponse> UpdateClothingItemAsync(UpdateClothingItemRequest request);

    public Task DeleteClothingItemAsync(int id);

    public List<string> GetClothingCategories();
}