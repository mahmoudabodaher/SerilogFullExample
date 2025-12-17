using SerilogDemo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SerilogDemo.Domain.Interfaces;

/// <summary>
/// Repository interface for Product entity.
/// Following Repository Pattern - abstracts data access.
/// </summary>
public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(Product product);
    Task<Product?> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}