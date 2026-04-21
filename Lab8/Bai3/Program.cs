using Bai3.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("Bai3Db"));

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

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseCors("AllowVueApp");

app.MapGet("/api/products", async (AppDbContext db) =>
    Results.Ok(await db.Products.ToListAsync()));

app.MapGet("/api/cart", async (AppDbContext db) =>
    Results.Ok(await db.CartItems.Include(c => c.Product).Select(c => new
    {
        c.Id,
        c.ProductId,
        c.Quantity,
        ProductName = c.Product.Name,
        ProductPrice = c.Product.Price,
        Total = c.Product.Price * c.Quantity
    }).ToListAsync()));

app.MapPost("/api/cart", async (AddToCartRequest request, AppDbContext db) =>
{
    var product = await db.Products.FindAsync(request.ProductId);
    if (product == null)
        return Results.BadRequest(new { message = "Product not found." });

    var existing = await db.CartItems.FirstOrDefaultAsync(c => c.ProductId == request.ProductId);
    if (existing != null)
    {
        existing.Quantity += request.Quantity > 0 ? request.Quantity : 1;
    }
    else
    {
        db.CartItems.Add(new Bai3.Models.CartItem
        {
            ProductId = request.ProductId,
            Quantity = request.Quantity > 0 ? request.Quantity : 1
        });
    }

    await db.SaveChangesAsync();

    var cart = await db.CartItems.Include(c => c.Product).Select(c => new
    {
        c.Id,
        c.ProductId,
        c.Quantity,
        ProductName = c.Product.Name,
        ProductPrice = c.Product.Price,
        Total = c.Product.Price * c.Quantity
    }).ToListAsync();

    return Results.Ok(new { message = "Added to cart!", cart });
});

app.MapDelete("/api/cart/{id}", async (int id, AppDbContext db) =>
{
    var item = await db.CartItems.FindAsync(id);
    if (item == null)
        return Results.NotFound(new { message = "Cart item not found." });

    db.CartItems.Remove(item);
    await db.SaveChangesAsync();

    var cart = await db.CartItems.Include(c => c.Product).Select(c => new
    {
        c.Id,
        c.ProductId,
        c.Quantity,
        ProductName = c.Product.Name,
        ProductPrice = c.Product.Price,
        Total = c.Product.Price * c.Quantity
    }).ToListAsync();

    return Results.Ok(new { message = "Removed from cart.", cart });
});

app.Run();

record AddToCartRequest(int ProductId, int Quantity = 1);
