public sealed class DeleteCategoryHandler(ICategoryRepository categoryRepository, IProductRepository productRepository)
{
    public async Task<Result> Handle(Guid categoryId, CancellationToken ct = default)
    {
        var categoryFounded = await categoryRepository.GetByIdAsync(categoryId, ct);

        if(categoryFounded is null)
        {
            return Result.IsFail(new Error("categoria-invalida","Categoria no encontrada"));
        }

        var categoryWithProducts = await productRepository.GetProductsByCategoryIdAsync(categoryId, ct);

        if (categoryWithProducts.Count > 0)
        {
            return Result.IsFail(new Error("categoria-con-productos","No se puede eliminar una categoria con productos"));
        }

        await categoryRepository.DeleteAsync(categoryFounded, ct);

        return Result.Ok();
    }
}