public sealed class GetProductByIdHandler(IProductRepository productRepository)
{
    public async Task<ProductQuery?> Handle(Guid productId, CancellationToken ct = default)
    {
        var productFounded = await productRepository.GetByIdAsync(productId, ct);

        if (productFounded is null)
        {
            return null;
        }

        return new ProductQuery(productFounded.Id, productFounded.Name, productFounded.Description, productFounded.Price, productFounded.Stock, productFounded.Category!.Name, productFounded.CreatedAt);
    }
}
