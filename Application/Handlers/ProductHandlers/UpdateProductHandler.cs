public sealed class UpdateProductHandler(IProductRepository productRepository)
{
    public async Task<Result> Handle(UpdateProductCommand command, CancellationToken ct = default)
    {
        var productFounded = await productRepository.GetByIdAsync(command.id, ct);

        if(productFounded is null)
        {
            return Result.IsFail(new Error("producto-invalido","Producto no encontrado"));
        }

        var productEdited = productFounded.Actualizar(command.Name, command.Price, command.Description, command.Stock);

        if (!productEdited.Success)
        {
            return productEdited;
        }

        await productRepository.UpdateAsync(productFounded, ct);

        return Result.Ok();
    }
}