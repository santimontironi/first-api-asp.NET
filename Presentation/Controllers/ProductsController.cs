using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(
    CreateProductHandler createHandler,
    UpdateProductHandler updateHandler,
    DeleteProductHandler deleteHandler,
    GetAllProductsHandler getAllHandler,
    GetProductByIdHandler getByIdHandler) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductQuery>>> GetAll(CancellationToken ct) //ActionResult es la respuesta HTTP
    {
        return Ok(await getAllHandler.Handle(ct)); //Ok es 200
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductQuery>> GetById(Guid id, CancellationToken ct)
    {
        var product = await getByIdHandler.Handle(id, ct);

        return product is null ? NotFound() : Ok(product); //NotFound es 404
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductCommand command, CancellationToken ct)
    {
        var result = await createHandler.Handle(command, ct);

        return result.Success ? Created() : ToError(result.Fail!); //Created es 201 
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateProductCommand command, CancellationToken ct)
    {
        // El id de la URL manda: por lo tanto al id del command se le da el valor del id que viene por URL.
        var result = await updateHandler.Handle(command with { id = id }, ct);

        return result.Success ? NoContent() : ToError(result.Fail!);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await deleteHandler.Handle(id, ct);

        return result.Success ? NoContent() : ToError(result.Fail!);
    }

    // "producto-invalido" es el código que usan los handlers cuando el producto no existe.
    private ObjectResult ToError(Error error) =>
        error.Code == "producto-invalido" ? NotFound(error) : BadRequest(error);
}
