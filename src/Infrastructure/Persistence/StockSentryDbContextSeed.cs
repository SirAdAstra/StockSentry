using System.Drawing;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public static class StockSentryDbContextSeed
{
    public static async Task SeedAsync(StockSentryDbContext context)
    {
        if (await context.Categories.AnyAsync())
        {
            return;
        }

        var electronics = new Category { Name = "Electronics" };
        var supplier = new Supplier { Name = "TechCorp", ContactEmail = "info@techcorp.com", Phone = "+123456789" };
        var warehouse = new Warehouse { Name = "Main Warehouse", Location = "New York" };
        var admin = new User { Username = "admin", PasswordHash = "hash", Role= UserRole.Admin };

        context.Categories.Add(electronics);
        context.Suppliers.Add(supplier);
        context.Warehouses.Add(warehouse);
        context.Users.Add(admin);
        await context.SaveChangesAsync();

        var product = new Product
        {
            Name = "Laptop",
            SKU = "ELEC-LAP-001",
            CategoryId = electronics.Id,
            SupplierId = supplier.Id,
            ReorderThreshold = 5,
            UnitPrice = 1200.00m
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        var stockItem = new StockItem
        {
            ProductId = product.Id,
            WarehouseId = warehouse.Id,
            Quantity = 10
        };

        context.StockItems.Add(stockItem);
        await context.SaveChangesAsync();
    }
}