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
        var officeSupplies = new Category { Name = "Office Supplies" };
        var furniture = new Category { Name = "Furniture" };

        var techCorp = new Supplier { Name = "TechCorp", ContactEmail = "info@techcorp.com", Phone = "+123456789" };
        var officeLine = new Supplier { Name = "OfficeLine", ContactEmail = "sales@officeline.com", Phone = "+13125550142" };
        var woodWorks = new Supplier { Name = "WoodWorks", ContactEmail = "orders@woodworks.com", Phone = "+16175550199" };

        var mainWarehouse = new Warehouse { Name = "Main Warehouse", Location = "New York" };
        var northWarehouse = new Warehouse { Name = "North Warehouse", Location = "Chicago" };

        var admin = new User { Username = "admin", PasswordHash = "hash", Role = UserRole.Admin };

        var laptop = new Product
        {
            Name = "Laptop",
            SKU = "ELEC-LAP-001",
            Category = electronics,
            Supplier = techCorp,
            ReorderThreshold = 5,
            UnitPrice = 1200.00m
        };

        var monitor = new Product
        {
            Name = "Monitor 27 inch",
            SKU = "ELEC-MON-001",
            Category = electronics,
            Supplier = techCorp,
            ReorderThreshold = 4,
            UnitPrice = 320.00m
        };

        var wirelessMouse = new Product
        {
            Name = "Wireless Mouse",
            SKU = "ELEC-MOU-001",
            Category = electronics,
            Supplier = techCorp,
            ReorderThreshold = 20,
            UnitPrice = 25.00m
        };

        var usbHub = new Product
        {
            Name = "USB-C Hub",
            SKU = "ELEC-HUB-001",
            Category = electronics,
            Supplier = officeLine,
            ReorderThreshold = 10,
            UnitPrice = 45.00m
        };

        var a4Paper = new Product
        {
            Name = "A4 Paper 500 sheets",
            SKU = "OFF-PAP-001",
            Category = officeSupplies,
            Supplier = officeLine,
            ReorderThreshold = 50,
            UnitPrice = 6.50m
        };

        var pens = new Product
        {
            Name = "Ballpoint Pens box of 50",
            SKU = "OFF-PEN-001",
            Category = officeSupplies,
            Supplier = officeLine,
            ReorderThreshold = 15,
            UnitPrice = 12.00m
        };

        var stapler = new Product
        {
            Name = "Stapler",
            SKU = "OFF-STA-001",
            Category = officeSupplies,
            Supplier = officeLine,
            ReorderThreshold = 8,
            UnitPrice = 9.90m
        };

        var officeDesk = new Product
        {
            Name = "Office Desk",
            SKU = "FURN-DSK-001",
            Category = furniture,
            Supplier = woodWorks,
            ReorderThreshold = 3,
            UnitPrice = 450.00m
        };

        var officeChair = new Product
        {
            Name = "Office Chair",
            SKU = "FURN-CHR-001",
            Category = furniture,
            Supplier = woodWorks,
            ReorderThreshold = 5,
            UnitPrice = 210.00m
        };

        var bookshelf = new Product
        {
            Name = "Bookshelf",
            SKU = "FURN-SHF-001",
            Category = furniture,
            Supplier = woodWorks,
            ReorderThreshold = 2,
            UnitPrice = 180.00m
        };

        var monitorArm = new Product
        {
            Name = "Monitor Arm",
            SKU = "FURN-ARM-001",
            Category = furniture,
            Supplier = techCorp,
            ReorderThreshold = 6,
            UnitPrice = 75.00m
        };



        var stockItems = new[]
        {
            new StockItem { Product = laptop, Warehouse = mainWarehouse, Quantity = 10 },
            new StockItem { Product = laptop, Warehouse = northWarehouse, Quantity = 3 },
            new StockItem { Product = monitor, Warehouse = mainWarehouse, Quantity = 12 },
            new StockItem { Product = monitor, Warehouse = northWarehouse, Quantity = 4 },
            new StockItem { Product = wirelessMouse, Warehouse = mainWarehouse, Quantity = 60 },
            new StockItem { Product = wirelessMouse, Warehouse = northWarehouse, Quantity = 18 },
            new StockItem { Product = usbHub, Warehouse = mainWarehouse, Quantity = 25 },
            new StockItem { Product = a4Paper, Warehouse = mainWarehouse, Quantity = 200 },
            new StockItem { Product = a4Paper, Warehouse = northWarehouse, Quantity = 40 },
            new StockItem { Product = pens, Warehouse = mainWarehouse, Quantity = 30 },
            new StockItem { Product = stapler, Warehouse = mainWarehouse, Quantity = 14 },
            new StockItem { Product = officeDesk, Warehouse = mainWarehouse, Quantity = 6 },
            new StockItem { Product = officeDesk, Warehouse = northWarehouse, Quantity = 1 },
            new StockItem { Product = officeChair, Warehouse = mainWarehouse, Quantity = 12 },
            new StockItem { Product = bookshelf, Warehouse = northWarehouse, Quantity = 0 }
        };

        context.Categories.AddRange(electronics, officeSupplies, furniture);
        context.Suppliers.AddRange(techCorp, officeLine, woodWorks);
        context.Warehouses.AddRange(mainWarehouse, northWarehouse);
        context.Products.AddRange(laptop, monitor, wirelessMouse, usbHub, a4Paper, pens, stapler, officeDesk, officeChair, bookshelf, monitorArm);
        context.StockItems.AddRange(stockItems);
        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}