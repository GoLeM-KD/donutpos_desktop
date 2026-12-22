using DonutPos.Application.DTOs;

namespace DonutPos.Application.Interfaces;

public interface IInventoryService
{
    Task<List<InventoryItemDto>> GetItemsAsync(
        string? searchText = null,
        string? categoryId = null);

    Task<List<InventoryCategoryDto>> GetCategoriesAsync();
}