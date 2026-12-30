public sealed class GetAllProductsHandler(IProductRepository productRepository)
{
    public async Task<IReadOnlyList<ProductQuery>> Handle(CancellationToken ct = default)
    {
        var productsFounded = await productRepository.GetAllAsync(ct);

        return productsFounded.Select(p => new ProductQuery(p.Id, p.Name, p.Description, p.Price, p.Stock, p.Category.Name, p.CreatedAt)).ToList();
    }
}