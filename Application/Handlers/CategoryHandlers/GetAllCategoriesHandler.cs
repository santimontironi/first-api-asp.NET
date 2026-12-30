public sealed class GetAllCategoriesHandler(ICategoryRepository categoryRepository)
{
    public async Task<IReadOnlyList<CategorySummaryQuery>> Handle(CancellationToken ct = default)
    {
        var categoriesFounded = await categoryRepository.GetAllAsync(ct);

        return categoriesFounded.Select(c => new CategorySummaryQuery(c.Id, c.Name, c.CreatedAt)).ToList();
    }
}
