var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowVueApp");

var products = new List<Product>
{
    new(1, "Laptop", 15000000),
    new(2, "Mouse", 250000),
    new(3, "Keyboard", 800000)
};
var nextId = 4;

app.MapGet("/api/products", () => Results.Ok(products));

app.MapPost("/api/products", (ProductRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
        return Results.BadRequest(new { message = "Product name is required." });

    if (request.Price <= 0)
        return Results.BadRequest(new { message = "Price must be greater than 0." });

    var product = new Product(nextId++, request.Name.Trim(), request.Price);
    products.Add(product);

    return Results.Ok(new { message = "Product added successfully!", products });
});

app.Run();

record Product(int Id, string Name, decimal Price);
record ProductRequest(string Name, decimal Price);
