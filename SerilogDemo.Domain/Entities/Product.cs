using System;
using System.Collections.Generic;
using System.Text;

namespace SerilogDemo.Domain.Entities;

/// <summary>
/// Product entity - represents a product in our system.
/// This is a simple entity for demonstration purposes.
/// </summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
}
