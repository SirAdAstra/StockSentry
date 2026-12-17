using Application.Common;

namespace Application.Suppliers;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierDto>> GetAllAsync(CancellationToken ct);
    Task<SupplierDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<SupplierDto> CreateAsync(CreateSupplierRequest request, CancellationToken ct);
    Task<bool> UpdateAsync(int id, UpdateSupplierRequest request, CancellationToken ct);
    Task<DeleteResult> DeleteAsync(int id, CancellationToken ct);
}