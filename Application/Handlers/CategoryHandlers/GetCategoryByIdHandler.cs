public sealed class GetCategoryByIdHandler(ICategoryRepository categoryRepository, IProductRepository productRepository)
{
    public async Task<CategoryQuery?> Handle(Guid categoryId, CancellationToken ct = default)
    {
        var categoryFounded = await categoryRepository.GetByIdAsync(categoryId, ct);

        if (categoryFounded is null)
        {
            return null;
        }

        var productsFounded = await productRepository.GetProductsByCategoryIdAsync(categoryId, ct);

        var products = productsFounded.Select(p => new ProductQuery(p.Id, p.Name, p.Description, p.Price, p.Stock, categoryFounded.Name, p.CreatedAt)).ToList();

        return new CategoryQuery(categoryFounded.Id, categoryFounded.Name, categoryFounded.CreatedAt, products);
    }
}
