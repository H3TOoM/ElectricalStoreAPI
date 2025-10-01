using ElectricalStoreAPI.Data.Models;
using ElectricalStoreAPI.DTOs;

namespace ElectricalStoreAPI.Services.Base
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto> GetProductByIdAsync(int id);
        Task<ProductDto> AddProductAsync(ProductCreateDto product);
        Task<ProductDto> UpdateProductAsync(int id, ProductUpdateDto product);
        Task<bool> DeleteProductAsync(int id);
    }
}
