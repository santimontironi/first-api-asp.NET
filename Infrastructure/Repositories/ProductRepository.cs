using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

public sealed class ProductRepository(AppDbContext _context, ILogger<ProductRepository> _logger) : IProductRepository
{
    public async Task<Product> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            return await _context.Products.AsNoTracking().Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener el producto {ProductId}", id);
            throw;
        }
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
    {
        try
        {
            return await _context.Products.AsNoTracking().Include(p => p.Category).ToListAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener los productos");
            throw;
        }
    }

    public async Task<Product> AddAsync(Product product, CancellationToken ct = default)
    {
        try
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync(ct);
            return product;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear el producto {ProductName}", product.Name);
            throw;
        }
    }

    public async Task<Product> UpdateAsync(Product product, CancellationToken ct = default)
    {
        try
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync(ct);
            return product;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar el producto {ProductId}", product.Id);
            throw;
        }
    }

    public async Task<IReadOnlyList<Product>> GetProductsByCategoryIdAsync(Guid categoryId, CancellationToken ct = default)
    {
        try
        {
            return await _context.Products.AsNoTracking()
                .Where(p => p.CategoryId == categoryId)
                // EF Core busca en Categories la fila cuyo Id coincide con el CategoryId del producto
                // (relación definida en AppDbContext), hace un JOIN y la asigna en product.Category.
                .Include(p => p.Category)
                .ToListAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener los productos por categoría {CategoryId}", categoryId);
            throw;
        }
    }

    public async Task<Product> DeleteAsync(Product product, CancellationToken ct = default)
    {
        try
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync(ct);
            return product;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar el producto {ProductId}", product.Id);
            throw;
        }
    }
}