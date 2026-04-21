using Bai2.Models;
using Bai2.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<IProductService, ProductService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// GET /products - Lấy tất cả sản phẩm
app.MapGet("/products", (IProductService productService) =>
{
    var products = productService.GetAllProducts();
    return Results.Ok(products);
});

// GET /products/{id} - Lấy sản phẩm theo ID
app.MapGet("/products/{id}", (int id, IProductService productService) =>
{
    var product = productService.GetProductById(id);
    if (product == null)
    {
        return Results.NotFound(new { message = $"Không tìm thấy sản phẩm với ID {id}" });
    }
    return Results.Ok(product);
});

// POST /products - Thêm sản phẩm mới
app.MapPost("/products", (Product product, IProductService productService) =>
{
    if (string.IsNullOrWhiteSpace(product.Name))
    {
        return Results.BadRequest(new { message = "Tên sản phẩm không được để trống" });
    }

    if (product.Price <= 0)
    {
        return Results.BadRequest(new { message = "Giá sản phẩm phải lớn hơn 0" });
    }

    var newProduct = productService.AddProduct(product);
    return Results.Created($"/products/{newProduct.Id}", newProduct);
});

// PUT /products/{id} - Cập nhật sản phẩm
app.MapPut("/products/{id}", (int id, Product product, IProductService productService) =>
{
    if (string.IsNullOrWhiteSpace(product.Name))
    {
        return Results.BadRequest(new { message = "Tên sản phẩm không được để trống" });
    }

    if (product.Price <= 0)
    {
        return Results.BadRequest(new { message = "Giá sản phẩm phải lớn hơn 0" });
    }

    var updatedProduct = productService.UpdateProduct(id, product);
    if (updatedProduct == null)
    {
        return Results.NotFound(new { message = $"Không tìm thấy sản phẩm với ID {id}" });
    }

    return Results.Ok(updatedProduct);
});

// DELETE /products/{id} - Xóa sản phẩm
app.MapDelete("/products/{id}", (int id, IProductService productService) =>
{
    var deleted = productService.DeleteProduct(id);
    if (!deleted)
    {
        return Results.NotFound(new { message = $"Không tìm thấy sản phẩm với ID {id}" });
    }

    return Results.Ok(new { message = $"Đã xóa sản phẩm với ID {id}" });
});

app.Run();
