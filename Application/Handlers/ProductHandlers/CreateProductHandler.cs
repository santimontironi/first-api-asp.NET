public sealed class CreateProductHandler(IProductRepository productRepository, ICategoryRepository categoryRepository)
{
    public async Task<Result> Handle(CreateProductCommand command, CancellationToken ct = default)
    {
        var validateData = Product.ValidateProduct(command.Name, command.Price, command.Description, command.Stock);

        if (!validateData.Success)
        {
            return validateData;
        }

        var categoryFounded = await categoryRepository.GetByIdAsync(command.CategoryId, ct);

        if (categoryFounded is null)
        {
            return Result.IsFail(new Error("categoria-invalida","Categoria no encontrada"));
        }

        Product newProduct = new Product(command.Name, command.Price, command.Description, command.Stock, command.CategoryId);

        await productRepository.AddAsync(newProduct, ct);

        return Result.Ok();
    }
}