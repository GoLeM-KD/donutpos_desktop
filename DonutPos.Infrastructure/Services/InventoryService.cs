
using DonutPos.Application.DTOs;
using DonutPos.Application.Enums;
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
        string? categoryId = null,
        InventorySearchMode searchMode = InventorySearchMode.Name)
    {
        var query =
            from item in _context.ItemMsts.AsNoTracking()
            join category in _context.CategoryMsts.AsNoTracking()
                on item.CateId equals category.CateId
            select new { item, category };

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            searchText = searchText.Trim();

            switch (searchMode)
            {
                case InventorySearchMode.Name:
                    query = query.Where(x =>
                        x.item.ItemName.Contains(searchText));
                    break;

                case InventorySearchMode.ItemId:
                    query = query.Where(x =>
                        x.item.ItemId.Substring(
                            x.item.ItemId.Length - 5
                        ).Contains(searchText));
                    break;

                case InventorySearchMode.Barcode:
                    query = query.Where(x =>
                     x.item.Barcode.Contains(searchText));

                    break;
            }
        }

        if (!string.IsNullOrWhiteSpace(categoryId))
        {
            query = query.Where(x =>
                x.item.CateId == categoryId);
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

                Barcode = x.item.Barcode,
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
