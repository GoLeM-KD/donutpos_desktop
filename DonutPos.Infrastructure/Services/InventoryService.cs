
using DonutPos.Application.DTOs;
using DonutPos.Application.Interfaces;
using DonutPos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DonutPos.Infrastructure.Services;

public class InventoryService : IInventoryService
{
    private readonly PosDbContext _context;

    public InventoryService(PosDbContext context)
    {
        _context = context;
    }

    public async Task<List<InventoryItemDto>> GetItemsAsync(
        string? searchText = null,
        string? categoryId = null)
    {
        var query =
            from item in _context.ItemMsts.AsNoTracking()
            join category in _context.CategoryMsts.AsNoTracking()
                on item.Category equals category.CateId
            select new { item, category };

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            searchText = searchText.Trim();

            query = query.Where(x =>
                x.item.ItemName.Contains(searchText));
        }

        if (!string.IsNullOrWhiteSpace(categoryId))
        {
            query = query.Where(x =>
                x.item.Category == categoryId);
        }

        return await query
            .OrderBy(x => x.item.ItemName)
            .Select(x => new InventoryItemDto
            {
                ItemID = x.item.ItemId,
                FakeItemID = x.item.ItemId.Substring(
                    x.item.ItemId.Length - 5),

                ItemName = x.item.ItemName,
                SinName = x.item.SinName,

                BuyPrice = x.item.BuyPrice,
                SellPrice = x.item.SellPrice,
                Qty = x.item.Qty,

                ActiveStatus = x.item.ActiveStatus,
                Category = x.category.CateName
            })
            .ToListAsync();
    }


    public async Task<List<InventoryCategoryDto>> GetCategoriesAsync()
    {
        return await _context.CategoryMsts
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.CateName)
            .Select(c => new InventoryCategoryDto
            {
                CateId = c.CateId,
                CateName = c.CateName
            })
            .ToListAsync();
    }
}
