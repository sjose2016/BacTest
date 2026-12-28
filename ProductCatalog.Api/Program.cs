using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
var products = new ConcurrentDictionary<Guid, Product>();

if (app.Environment.IsDevelopment())
{
   //comment section
   // Add values to test 
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
    app.UseHttpsRedirection();
}

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

var productRoutes = app.MapGroup("/api/products");

productRoutes.MapGet("/", () =>
    Results.Ok(products.Values.OrderBy(product => product.Name)));

productRoutes.MapGet("/{id:guid}", (Guid id) =>
    products.TryGetValue(id, out var product)
        ? Results.Ok(product)
        : Results.NotFound());

productRoutes.MapPost("/", (CreateProductRequest request) =>
{
    var errors = Validate(request.Name, request.Price);
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    var product = new Product(Guid.NewGuid(), request.Name.Trim(), request.Price);
    products[product.Id] = product;
    return Results.Created($"/api/products/{product.Id}", product);
});

productRoutes.MapPut("/{id:guid}", (Guid id, UpdateProductRequest request) =>
{
    var errors = Validate(request.Name, request.Price);
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    if (!products.ContainsKey(id))
    {
        return Results.NotFound();
    }

    var product = new Product(id, request.Name.Trim(), request.Price);
    products[id] = product;
    return Results.Ok(product);
});

productRoutes.MapDelete("/{id:guid}", (Guid id) =>
    products.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound());

app.Run();

static Dictionary<string, string[]> Validate(string name, decimal price)
{
    var errors = new Dictionary<string, string[]>();
    if (string.IsNullOrWhiteSpace(name))
    {
        errors["name"] = ["Name is required."];
    }

    if (price < 0)
    {
        errors["price"] = ["Price must be zero or greater."];
    }

    return errors;
}

internal sealed record Product(Guid Id, string Name, decimal Price);
internal sealed record CreateProductRequest(string Name, decimal Price);
internal sealed record UpdateProductRequest(string Name, decimal Price);

public partial class Program { }
