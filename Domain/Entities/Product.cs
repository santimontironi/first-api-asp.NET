public sealed class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public string Description { get; private set; }
    public Guid CategoryId { get; private set; } // para guardar: a qué categoría pertenece 
    public Category? Category { get; private set; } // para leer: sus datos (nombre, etc.), con Include
    public int Stock { get; private set; }

    public DateOnly CreatedAt { get; private set; }

    private Product(){}

    public static Result ValidateProduct(string name, decimal price, string description, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.IsFail(new Error("nombreInvalido", "El producto debe tener un nombre válido."));

        if (price <= 0)
            return Result.IsFail(new Error("precioInvalido", "El precio del producto debe ser mayor que cero."));

        if (stock < 0)
            return Result.IsFail(new Error("stockInvalido", "El stock del producto no puede ser negativo."));

        return Result.Ok();
    }

    public Result Actualizar(string name, decimal price, string description, int stock){
        var validations = ValidateProduct(name, price, description, stock);

        if (!validations.Success)
        {
            return validations;
        }

        Name = name;
        Price = price;
        Description = description;
        Stock = stock;

        return Result.Ok();
    }

    public Product(string name, decimal price, string description, int stock, Guid categoryId)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateOnly.FromDateTime(DateTime.Now);
        Name = name;
        Price = price;
        Description = description;
        CategoryId = categoryId;
        Stock = stock;
    }
}