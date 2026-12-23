public interface IProductRepository
{
    Task<Product> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default);
    Task<Product> AddAsync(Product product, CancellationToken ct = default);
    Task<Product> UpdateAsync(Product product, CancellationToken ct = default);
    Task<Product> DeleteAsync(Product product, CancellationToken ct = default);
    Task<IReadOnlyList<Product>> GetProductsByCategoryIdAsync(Guid categoryId, CancellationToken ct = default);
}