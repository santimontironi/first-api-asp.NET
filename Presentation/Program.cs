using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options => //esta variable de la bd esta en la pc instalada con el comando de dotnet user-secrets
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// ¿Por qué los repositorios se registran con interfaz y los handlers directo con su clase?
// Depende de quién los usa y de si ese proyecto puede ver la clase:
// - Repositorio: lo usan los handlers (Application), pero la clase está en Infrastructure y Application no la referencia.
//   Como no pueden nombrar ProductRepository, piden IProductRepository, que sí está en Application.
//   .NET no puede crear una interfaz, por eso acá se le indica qué clase entregar: <lo que se pide, lo que se entrega>.
// - Handler: lo usan los controllers (Presentation), que sí referencia a Application. Ven la clase y la piden directo.
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// Se registra cada handler para que .NET pueda crearlo (con sus repositorios) y pasárselo al controller que lo pida en su constructor.
// Van sin interfaz porque se piden directamente por su clase. Scoped = una instancia por cada request HTTP.
// Si falta alguno, el proyecto compila igual, pero falla al llamar a un endpoint del controller que lo usa.
builder.Services.AddScoped<CreateCategoryHandler>();
builder.Services.AddScoped<UpdateCategoryHandler>();
builder.Services.AddScoped<DeleteCategoryHandler>();
builder.Services.AddScoped<GetAllCategoriesHandler>();
builder.Services.AddScoped<GetCategoryByIdHandler>();

builder.Services.AddScoped<CreateProductHandler>();
builder.Services.AddScoped<UpdateProductHandler>();
builder.Services.AddScoped<DeleteProductHandler>();
builder.Services.AddScoped<GetAllProductsHandler>();
builder.Services.AddScoped<GetProductByIdHandler>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
