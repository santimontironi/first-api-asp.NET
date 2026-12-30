public sealed class CreateCategoryHandler(ICategoryRepository categoryRepository){
    public async Task<Result> Handle(CreateCategoryCommand command, CancellationToken ct = default)
    {
        var validationData = Category.ValidateCategory(command.Name);

        if (!validationData.Success)
        {
            return validationData;
        }
        
        Category newCategory = new Category(command.Name);

        await categoryRepository.AddAsync(newCategory, ct);

        return Result.Ok();
    }
}