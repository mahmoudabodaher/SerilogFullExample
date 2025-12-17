using SerilogDemo.Domain.Entities;
using SerilogDemo.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SerilogDemo.Infrastructure.Persistence;

/// <summary>
/// In-memory implementation of IProductRepository.
/// Uses a static list to simulate a database.
/// </summary>
public class InMemoryProductRepository : IProductRepository
{
    // Static list to persist data across requests (simulates database)
    private static readonly List<Product> _products = new()
    {
        new Product
        {
            Id = 1,
            Name = "iPhone 15 Pro",
            Description = "Apple's flagship smartphone",
            Price = 4999.99m,
            StockQuantity = 150,
            CreatedAt = DateTime.UtcNow.AddDays(-30),
            IsActive = true
        },
        new Product
        {
            Id = 2,
            Name = "Samsung Galaxy S24",
            Description = "Samsung's premium Android smartphone",
            Price = 3999.99m,
            StockQuantity = 200,
            CreatedAt = DateTime.UtcNow.AddDays(-25),
            IsActive = true
        },
        new Product
        {
            Id = 3,
            Name = "MacBook Pro 16\"",
            Description = "Apple's professional laptop",
            Price = 12999.99m,
            StockQuantity = 50,
            CreatedAt = DateTime.UtcNow.AddDays(-20),
            IsActive = true
        }
    };

    private static int _nextId = 4;
    private static readonly object _lock = new();

    private readonly IAppLogger _logger;

    public InMemoryProductRepository(IAppLogger logger)
    {
        _logger = logger;
    }

    public Task<IEnumerable<Product>> GetAllAsync()
    {
        _logger.LogTracker(
            "Fetching all products from in-memory store",
            nameof(GetAllAsync),
            new { ProductCount = _products.Count });

        return Task.FromResult<IEnumerable<Product>>(_products.ToList());
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        _logger.LogTracker(
            $"Fetching product by ID: {id}",
            nameof(GetByIdAsync),
            new { RequestedId = id });

        var product = _products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            _logger.LogTracker(
                $"Product not found with ID: {id}",
                nameof(GetByIdAsync),
                new { RequestedId = id, Found = false });
        }

        return Task.FromResult(product);
    }

    public Task<Product> CreateAsync(Product product)
    {
        lock (_lock)
        {
            product.Id = _nextId++;
            product.CreatedAt = DateTime.UtcNow;
            _products.Add(product);

            _logger.LogTracker(
                "Product created successfully",
                nameof(CreateAsync),
                new { ProductId = product.Id, ProductName = product.Name });

            return Task.FromResult(product);
        }
    }

    public Task<Product?> UpdateAsync(Product product)
    {
        lock (_lock)
        {
            var existingProduct = _products.FirstOrDefault(p => p.Id == product.Id);

            if (existingProduct == null)
            {
                _logger.LogTracker(
                    "Update failed - Product not found",
                    nameof(UpdateAsync),
                    new { RequestedId = product.Id, Found = false });
                return Task.FromResult<Product?>(null);
            }

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.StockQuantity = product.StockQuantity;
            existingProduct.IsActive = product.IsActive;
            existingProduct.UpdatedAt = DateTime.UtcNow;

            _logger.LogTracker(
                "Product updated successfully",
                nameof(UpdateAsync),
                new { ProductId = product.Id, ProductName = product.Name });

            return Task.FromResult<Product?>(existingProduct);
        }
    }

    public Task<bool> DeleteAsync(int id)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                _logger.LogTracker(
                    "Delete failed - Product not found",
                    nameof(DeleteAsync),
                    new { RequestedId = id, Found = false });
                return Task.FromResult(false);
            }

            _products.Remove(product);

            _logger.LogTracker(
                "Product deleted successfully",
                nameof(DeleteAsync),
                new { ProductId = id, ProductName = product.Name });

            return Task.FromResult(true);
        }
    }

    public Task<bool> ExistsAsync(int id)
    {
        return Task.FromResult(_products.Any(p => p.Id == id));
    }
}