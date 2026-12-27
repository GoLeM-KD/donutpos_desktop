using DonutPos.Application.DTOs;

namespace DonutPos.Application.Interfaces;

public interface IProductService
{
    Task CreateProductAsync(CreateProductDto product);

    Task UpdateProductAsync(UpdateProductDto product);

    Task DeleteProductAsync(string itemId);
}