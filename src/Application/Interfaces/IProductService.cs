using System.Collections.Generic;
using System.Threading.Tasks;
using ProductApp.Application.DTOs;

namespace ProductApp.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDTO>> GetAllProductsAsync();
    Task<ProductDTO?> GetProductByIdAsync(int id);
    Task<ProductDTO> CreateProductAsync(ProductDTO productDto);
    Task<ProductDTO> UpdateProductAsync(ProductDTO productDto);
    Task<bool> DeleteProductAsync(int id);
    Task<bool> ProductExistsAsync(int id);
}