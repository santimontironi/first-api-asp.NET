public sealed class UpdateCategoryHandler(ICategoryRepository categoryRepository)
{
    public async Task<Result> Handle(UpdateCategoryCommand command, CancellationToken ct = default)
    {
        var categoryFounded = await categoryRepository.GetByIdAsync(command.id, ct);

        if(categoryFounded is null)
        {
            return Result.IsFail(new Error("categoria-invalida","Categoria no encontrada"));
        }

        var categoryEdited = categoryFounded.Actualizar(command.Name);

        if (!categoryEdited.Success)
        {
            return categoryEdited;
        }

        await categoryRepository.UpdateAsync(categoryFounded, ct);

        return Result.Ok();
    }
}
