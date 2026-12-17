using Application.Suppliers;
using Application.Common;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class SupplierService(StockSentryDbContext context) : ISupplierService
{
    public async Task<IReadOnlyList<SupplierDto>> GetAllAsync(CancellationToken ct)
    {
        return await context.Suppliers
            .OrderBy(s => s.Name)
            .Select(s => new SupplierDto(s.Id, s.Name, s.ContactEmail, s.Phone))
            .ToListAsync(ct);
    }

    public async Task<SupplierDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await context.Suppliers
            .Where(s => s.Id == id)
            .Select(s => new SupplierDto(s.Id, s.Name, s.ContactEmail, s.Phone))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<SupplierDto> CreateAsync(CreateSupplierRequest request, CancellationToken ct)
    {
        var supplier = new Supplier { Name = request.Name, ContactEmail = request.ContactEmail, Phone = request.Phone };

        context.Suppliers.Add(supplier);
        await context.SaveChangesAsync(ct);
        
        return new SupplierDto(supplier.Id, supplier.Name, supplier.ContactEmail, supplier.Phone);
    }

    public async Task<bool> UpdateAsync(int id, UpdateSupplierRequest request, CancellationToken ct)
    {
        var supplier = await context.Suppliers.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (supplier is null)
        {
            return false;
        }

        supplier.Name = request.Name;
        supplier.ContactEmail = request.ContactEmail;
        supplier.Phone = request.Phone;
        await context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<DeleteResult> DeleteAsync(int id, CancellationToken ct)
    {
        var supplier = await context.Suppliers.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (supplier is null)
        {
            return DeleteResult.NotFound;
        }

        if (await context.Products.AnyAsync(p => p.SupplierId == id, ct))
        {
            return DeleteResult.HasDependents;
        }

        context.Suppliers.Remove(supplier);
        await context.SaveChangesAsync(ct);
        return DeleteResult.Deleted;
    }
}