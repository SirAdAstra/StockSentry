using Application.Common;

namespace Application.Warehouses;

public interface IWarehouseService
{
    Task<IReadOnlyList<WarehouseDto>> GetAllAsync(CancellationToken ct);
    Task<WarehouseDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<WarehouseDto> CreateAsync(CreateWarehouseRequest request, CancellationToken ct);
    Task<bool> UpdateAsync(int id, UpdateWarehouseRequest request, CancellationToken ct);
    Task<DeleteResult> DeleteAsync(int id, CancellationToken ct);
}