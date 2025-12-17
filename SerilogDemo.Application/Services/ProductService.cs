using SerilogDemo.Application.Interfaces;
using SerilogDemo.Domain.Entities;
using SerilogDemo.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SerilogDemo.Application.Services;

/// <summary>
/// Product service implementation with logging.
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IAppLogger _logger;

    public ProductService(IProductRepository repository, IAppLogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        _logger.LogTracker(
            "Service: Starting to fetch all products",
            nameof(GetAllProductsAsync));

        try
        {
            var products = await _repository.GetAllAsync();
            var productList = products.ToList();

            _logger.LogTracker(
                $"Service: Successfully retrieved {productList.Count} products",
                nameof(GetAllProductsAsync),
                new { TotalCount = productList.Count });

            return productList;
        }
        catch (Exception ex)
        {
            _logger.LogException(
                "Service: Failed to fetch products",
                nameof(GetAllProductsAsync),
                ex);
            throw;
        }
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        _logger.LogTracker(
            $"Service: Fetching product with ID: {id}",
            nameof(GetProductByIdAsync),
            new { ProductId = id });

        try
        {
            var product = await _repository.GetByIdAsync(id);

            _logger.LogTracker(
                product != null
                    ? $"Service: Product found - {product.Name}"
                    : $"Service: Product not found with ID: {id}",
                nameof(GetProductByIdAsync),
                new { ProductId = id, Found = product != null });

            return product;
        }
        catch (Exception ex)
        {
            _logger.LogException(
                $"Service: Error fetching product with ID: {id}",
                nameof(GetProductByIdAsync),
                ex,
                new { ProductId = id });
            throw;
        }
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        _logger.LogTracker(
            "Service: Creating new product",
            nameof(CreateProductAsync),
            new { ProductName = product.Name, Price = product.Price });

        try
        {
            ValidateProduct(product);
            var createdProduct = await _repository.CreateAsync(product);

            _logger.LogTracker(
                "Service: Product created successfully",
                nameof(CreateProductAsync),
                new { ProductId = createdProduct.Id, ProductName = createdProduct.Name });

            return createdProduct;
        }
        catch (Exception ex)
        {
            _logger.LogException(
                "Service: Failed to create product",
                nameof(CreateProductAsync),
                ex,
                new { ProductName = product.Name });
            throw;
        }
    }

    public async Task<Product?> UpdateProductAsync(int id, Product product)
    {
        _logger.LogTracker(
            $"Service: Updating product with ID: {id}",
            nameof(UpdateProductAsync),
            new { ProductId = id, NewName = product.Name });

        try
        {
            var exists = await _repository.ExistsAsync(id);
            if (!exists)
            {
                _logger.LogTracker(
                    $"Service: Cannot update - Product not found with ID: {id}",
                    nameof(UpdateProductAsync),
                    new { ProductId = id, Found = false });
                return null;
            }

            ValidateProduct(product);
            product.Id = id;
            var updatedProduct = await _repository.UpdateAsync(product);

            _logger.LogTracker(
                "Service: Product updated successfully",
                nameof(UpdateProductAsync),
                new { ProductId = id, ProductName = updatedProduct?.Name });

            return updatedProduct;
        }
        catch (Exception ex)
        {
            _logger.LogException(
                $"Service: Failed to update product with ID: {id}",
                nameof(UpdateProductAsync),
                ex,
                new { ProductId = id });
            throw;
        }
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        _logger.LogTracker(
            $"Service: Deleting product with ID: {id}",
            nameof(DeleteProductAsync),
            new { ProductId = id });

        try
        {
            var result = await _repository.DeleteAsync(id);

            _logger.LogTracker(
                result ? "Service: Product deleted successfully" : "Service: Product not found",
                nameof(DeleteProductAsync),
                new { ProductId = id, Deleted = result });

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogException(
                $"Service: Failed to delete product with ID: {id}",
                nameof(DeleteProductAsync),
                ex,
                new { ProductId = id });
            throw;
        }
    }

    private void ValidateProduct(Product product)
    {
        _logger.LogTracker(
            "Service: Validating product data",
            nameof(ValidateProduct),
            new { ProductName = product.Name });

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(product.Name))
            errors.Add("Product name is required");

        if (product.Price <= 0)
            errors.Add("Product price must be greater than zero");

        if (product.StockQuantity < 0)
            errors.Add("Stock quantity cannot be negative");

        if (errors.Any())
        {
            var exception = new ArgumentException(string.Join("; ", errors));
            _logger.LogException(
                "Service: Product validation failed",
                nameof(ValidateProduct),
                exception,
                new { ValidationErrors = errors });
            throw exception;
        }

        _logger.LogTracker(
            "Service: Product validation passed",
            nameof(ValidateProduct));
    }
}