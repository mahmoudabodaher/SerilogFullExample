using SerilogDemo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SerilogDemo.Application.Interfaces;

/// <summary>
/// Service interface for Product operations.
/// </summary>
public interface IProductService
{
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task<Product> CreateProductAsync(Product product);
    Task<Product?> UpdateProductAsync(int id, Product product);
    Task<bool> DeleteProductAsync(int id);
}