using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ProductApp.Application.DTOs;
using ProductApp.Application.Interfaces;
using ProductApp.Domain.Entities;
using ProductApp.Domain.Interfaces;

namespace ProductApp.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<IEnumerable<ProductDTO>> GetAllProductsAsync()
    {
        var products = await _productRepository.GetAllAsync();
        var productDtos = new List<ProductDTO>();

        foreach (var product in products)
        {
            productDtos.Add(MapToDTO(product));
        }

        return productDtos;
    }

    public async Task<ProductDTO?> GetProductByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        return product == null ? null : MapToDTO(product);
    }

    public async Task<ProductDTO> CreateProductAsync(ProductDTO productDto)
    {
        var product = MapToEntity(productDto);
        product.CreatedAt = DateTime.Now;
        product.IsActive = true;

        var createdProduct = await _productRepository.AddAsync(product);
        return MapToDTO(createdProduct);
    }

    public async Task<ProductDTO> UpdateProductAsync(ProductDTO productDto)
    {
        var product = MapToEntity(productDto);
        product.UpdatedAt = DateTime.Now;

        await _productRepository.UpdateAsync(product);
        return productDto;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var exists = await _productRepository.ExistsAsync(id);
        if (!exists)
        {
            return false;
        }

        await _productRepository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> ProductExistsAsync(int id)
    {
        return await _productRepository.ExistsAsync(id);
    }

    private static ProductDTO MapToDTO(Product product)
    {
        return new ProductDTO
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Category = product.Category,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt,
            IsActive = product.IsActive
        };
    }

    private static Product MapToEntity(ProductDTO dto)
    {
        return new Product
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            Category = dto.Category,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            IsActive = dto.IsActive
        };
    }
}