using Application.Categories;
using Application.Common;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class CategoryService(StockSentryDbContext context) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct)
    {
        return await context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name))
            .ToListAsync(ct);
    }

    public async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await context.Categories
            .Where(c => c.Id == id)
            .Select(c => new CategoryDto(c.Id, c.Name))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request, CancellationToken ct)
    {
        var category = new Category { Name = request.Name };

        context.Categories.Add(category);
        await context.SaveChangesAsync(ct);

        return new CategoryDto(category.Id, category.Name);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCategoryRequest request, CancellationToken ct)
    {
        var category = await context.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (category is null)
        {
            return false;
        }

        category.Name = request.Name;
        await context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<DeleteResult> DeleteAsync(int id, CancellationToken ct)
    {
        var category = await context.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (category is null)
        {
            return DeleteResult.NotFound;
        }

        if (await context.Products.AnyAsync(p => p.CategoryId == id, ct))
        {
            return DeleteResult.HasDependents;
        }

        context.Categories.Remove(category);
        await context.SaveChangesAsync(ct);
        return DeleteResult.Deleted;
    }
}