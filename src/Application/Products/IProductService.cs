using Application.Common;

namespace Application.Products;

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken ct);
    Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<ProductWriteResult> CreateAsync(CreateProductRequest request, CancellationToken ct);
    Task<ProductWriteResult> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct);
    Task<DeleteResult> DeleteAsync(int id, CancellationToken ct);
}