public sealed class DeleteProductHandler(IProductRepository productRepository)
{
    public async Task<Result> Handle(Guid productId, CancellationToken ct = default)
    {
        var productFounded = await productRepository.GetByIdAsync(productId, ct);

        if(productFounded is null)
        {
            return Result.IsFail(new Error("producto-invalido","Producto no encontrado"));
        }

        await productRepository.DeleteAsync(productFounded, ct);

        return Result.Ok();
    }
}