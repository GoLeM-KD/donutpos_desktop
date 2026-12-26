using DonutPos.Application.DTOs;
using DonutPos.Application.Interfaces;
using DonutPos.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace DonutPos.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly PosDbContext _context;

    public ProductService(PosDbContext context)
    {
        _context = context;
    }

    public async Task CreateProductAsync(CreateProductDto product)
    {
        var parameters = new[]
        {
        new SqlParameter("@Item_Name", SqlDbType.VarChar, 255)
        {
            Value = product.ItemName
        },
        new SqlParameter("@Sinhala_Name", SqlDbType.NVarChar, 255)
        {
            Value = (object?)product.SinName ?? DBNull.Value
        },
        new SqlParameter("@Buy_Price", SqlDbType.Money)
        {
            Value = product.BuyPrice
        },
        new SqlParameter("@Sell_Price", SqlDbType.Money)
        {
            Value = product.SellPrice
        },
        new SqlParameter("@Qty", SqlDbType.Decimal)
        {
            Precision = 12,
            Scale = 3,
            Value = product.Qty
        },
        new SqlParameter("@Created_BY", SqlDbType.VarChar, 8)
        {
            Value = product.CreatedBy
        },
        new SqlParameter("@Category_ID", SqlDbType.VarChar, 8)
        {
            Value = product.CategoryId
        },
        new SqlParameter("@Barcode", SqlDbType.NVarChar, 255)
        {
            Value = (object?)product.Barcode ?? DBNull.Value
        },
        new SqlParameter("@Is_Weighted", SqlDbType.Bit)
        {
            Value = product.IsWeighted
        }
    };

        try
        {

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.SOFT_SP_0001_CREATE_AN_ITEM " +
                "@Item_Name, @Sinhala_Name, @Buy_Price, @Sell_Price, " +
                "@Qty, @Created_BY, @Category_ID, @Barcode, @Is_Weighted",
                parameters);

        }
        catch (Exception ex)
        {
            throw new Exception("Error creating product: " + ex.Message, ex);

        }
    }

    public Task UpdateProductAsync(UpdateProductDto product)
    {
        throw new NotImplementedException();
    }

    public Task DeleteProductAsync(string itemId)
    {
        throw new NotImplementedException();
    }
}