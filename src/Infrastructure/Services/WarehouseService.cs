using Application.Warehouses;
using Application.Common;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class WarehouseService(StockSentryDbContext context) : IWarehouseService
{
    public async Task<IReadOnlyList<WarehouseDto>> GetAllAsync(CancellationToken ct)
    {
        return await context.Warehouses
            .OrderBy(w => w.Name)
            .Select(w => new WarehouseDto(w.Id, w.Name, w.Location))
            .ToListAsync(ct);
    }

    public async Task<WarehouseDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await context.Warehouses
            .Where(w => w.Id == id)
            .Select(w => new WarehouseDto(w.Id, w.Name, w.Location))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<WarehouseDto> CreateAsync(CreateWarehouseRequest request, CancellationToken ct)
    {
        var warehouse = new Warehouse { Name = request.Name, Location = request.Location };

        context.Warehouses.Add(warehouse);
        await context.SaveChangesAsync(ct);
        
        return new WarehouseDto(warehouse.Id, warehouse.Name, warehouse.Location);
    }

    public async Task<bool> UpdateAsync(int id, UpdateWarehouseRequest request, CancellationToken ct)
    {
        var warehouse = await context.Warehouses.FirstOrDefaultAsync(w => w.Id == id, ct);
        if (warehouse is null)
        {
            return false;
        }

        warehouse.Name = request.Name;
        warehouse.Location = request.Location;
        await context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<DeleteResult> DeleteAsync(int id, CancellationToken ct)
    {
        var warehouse = await context.Warehouses.FirstOrDefaultAsync(w => w.Id == id, ct);
        if (warehouse is null)
        {
            return DeleteResult.NotFound;
        }

        if (await context.StockItems.AnyAsync(s => s.WarehouseId == id, ct) ||
            await context.LowStockAlerts.AnyAsync(a => a.WarehouseId == id, ct))
        {
            return DeleteResult.HasDependents;
        }

        context.Warehouses.Remove(warehouse);
        await context.SaveChangesAsync(ct);
        
        return DeleteResult.Deleted;
    }
}