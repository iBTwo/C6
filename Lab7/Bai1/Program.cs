using Bai1.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

// In-memory data store with sample data
var products = new List<Product>
{
    new() { Id = 1, Name = "iPhone 15", Price = 22990000, Category = "Điện thoại" },
    new() { Id = 2, Name = "Samsung Galaxy S24", Price = 18990000, Category = "Điện thoại" },
    new() { Id = 3, Name = "MacBook Air M3", Price = 27990000, Category = "Laptop" },
    new() { Id = 4, Name = "Dell XPS 15", Price = 32000000, Category = "Laptop" },
    new() { Id = 5, Name = "AirPods Pro 2", Price = 5990000, Category = "Phụ kiện" },
    new() { Id = 6, Name = "Logitech MX Master 3S", Price = 2490000, Category = "Phụ kiện" },
    new() { Id = 7, Name = "iPad Air M2", Price = 16490000, Category = "Tablet" },
    new() { Id = 8, Name = "Sony WH-1000XM5", Price = 7490000, Category = "Phụ kiện" },
};
var nextId = 9;

// GET /api/products
app.MapGet("/api/products", () => Results.Ok(products));

// POST /api/products
app.MapPost("/api/products", (Product product) =>
{
    product.Id = nextId++;
    products.Add(product);
    return Results.Created($"/api/products/{product.Id}", product);
});

// PUT /api/products/{id}
app.MapPut("/api/products/{id}", (int id, Product updated) =>
{
    var product = products.FirstOrDefault(p => p.Id == id);
    if (product is null)
        return Results.NotFound(new { message = $"Product with id {id} not found" });

    product.Name = updated.Name;
    product.Price = updated.Price;
    product.Category = updated.Category;
    return Results.Ok(product);
});

// DELETE /api/products/{id}
app.MapDelete("/api/products/{id}", (int id) =>
{
    var product = products.FirstOrDefault(p => p.Id == id);
    if (product is null)
        return Results.NotFound(new { message = $"Product with id {id} not found" });

    products.Remove(product);
    return Results.Ok(new { message = $"Product with id {id} deleted" });
});

app.Run();
