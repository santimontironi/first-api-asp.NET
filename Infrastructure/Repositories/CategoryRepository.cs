using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

public sealed class CategoryRepository(AppDbContext _context, ILogger<CategoryRepository> _logger) : ICategoryRepository
{
    public async Task<Category> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            return await _context.Categories.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener la categoría {CategoryId}", id);
            throw;
        }
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default)
    {
        try
        {
            return await _context.Categories.AsNoTracking().ToListAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener las categorías");
            throw;
        }
    }

    public async Task<Category> AddAsync(Category category, CancellationToken ct = default)
    {
        try
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync(ct);
            return category;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear la categoría {CategoryName}", category.Name);
            throw;
        }
    }

    public async Task<Category> UpdateAsync(Category category, CancellationToken ct = default)
    {
        try
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync(ct);
            return category;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar la categoría {CategoryId}", category.Id);
            throw;
        }
    }

    public async Task<Category> DeleteAsync(Category category, CancellationToken ct = default)
    {
        try
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync(ct);
            return category;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar la categoría {CategoryId}", category.Id);
            throw;
        }
    }
}