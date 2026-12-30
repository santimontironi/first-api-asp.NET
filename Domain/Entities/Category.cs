public sealed class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }

    public DateOnly CreatedAt { get; private set; }

    private Category(){}

    public static Result ValidateCategory(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.IsFail(new Error("nombreInvalido", "La categoría debe tener un nombre válido."));

        return Result.Ok();
    }

    public Result Actualizar(string name){
        var validations = ValidateCategory(name);

        if (!validations.Success)
        {
            return validations;
        }

        Name = name;

        return Result.Ok();
    }

    public Category(string name)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateOnly.FromDateTime(DateTime.Now);
        Name = name;
    }
}