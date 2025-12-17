using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SerilogDemo.Application.Interfaces;
using SerilogDemo.Domain.Entities;
using SerilogDemo.Domain.Interfaces;

namespace SerilogDemo.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IAppLogger _logger;

    public ProductsController(IProductService productService, IAppLogger logger)
    {
        _productService = productService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll()
    {
        _logger.LogTracker("Controller: GetAll products requested", nameof(GetAll));
        var products = await _productService.GetAllProductsAsync();
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        _logger.LogTracker($"Controller: GetById requested for ID: {id}", nameof(GetById));
        var product = await _productService.GetProductByIdAsync(id);

        if (product == null)
            return NotFound(new { Message = $"Product with ID {id} not found" });

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create([FromBody] CreateProductRequest request)
    {
        _logger.LogReceivedRequest(
            "Controller: Create product request",
            nameof(Create),
            new { request.Name, request.Price });

        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { Message = "Product name is required" });

        var product = new Product
        {
            Name = request.Name,
            Description = request.Description ?? string.Empty,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            IsActive = true
        };

        try
        {
            var created = await _productService.CreateProductAsync(product);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Product>> Update(int id, [FromBody] UpdateProductRequest request)
    {
        _logger.LogReceivedRequest(
            $"Controller: Update product request for ID: {id}",
            nameof(Update),
            new { id, request.Name, request.Price });

        var product = new Product
        {
            Id = id,
            Name = request.Name,
            Description = request.Description ?? string.Empty,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            IsActive = request.IsActive
        };

        try
        {
            var updated = await _productService.UpdateProductAsync(id, product);
            if (updated == null)
                return NotFound(new { Message = $"Product with ID {id} not found" });

            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogReceivedRequest($"Controller: Delete product ID: {id}", nameof(Delete));

        var deleted = await _productService.DeleteProductAsync(id);
        if (!deleted)
            return NotFound(new { Message = $"Product with ID {id} not found" });

        return NoContent();
    }

    [HttpGet("test-exception")]
    public IActionResult TestException()
    {
        _logger.LogTracker("Controller: Test exception endpoint", nameof(TestException));
        throw new InvalidOperationException("This is a test exception!");
    }
}

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}

public class UpdateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; } = true;
}
