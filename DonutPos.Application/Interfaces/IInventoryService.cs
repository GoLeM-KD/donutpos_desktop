using DonutPos.Application.DTOs;
using DonutPos.Application.Enums;

namespace DonutPos.Application.Interfaces;

public interface IInventoryService
{
    Task<List<InventoryItemDto>> GetItemsAsync(
        string? searchText = null,
        String? Barcode = null,
        InventorySearchMode searchMode = InventorySearchMode.Name);

    Task<List<InventoryCategoryDto>> GetCategoriesAsync();
}