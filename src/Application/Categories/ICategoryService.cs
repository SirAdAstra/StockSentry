using Application.Common;

namespace Application.Categories;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct);
    Task<CategoryDto?> GetByIdAsync(int id, CancellationToken ct);
    Task<CategoryDto> CreateAsync(CreateCategoryRequest request, CancellationToken ct);
    Task<bool> UpdateAsync(int id, UpdateCategoryRequest request, CancellationToken ct);
    Task<DeleteResult> DeleteAsync(int id, CancellationToken ct);
}