using Bai3.Models;
using Bai3.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container - Dependency Injection
builder.Services.AddSingleton<IProductService, ProductService>();
builder.Services.AddSingleton<IOrderService, OrderService>();

builder.Services.AddControllers();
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

// ===== PRODUCT ENDPOINTS =====
app.MapGet("/products", (IProductService productService) =>
{
    return Results.Ok(productService.GetAllProducts());
});

app.MapGet("/products/{id}", (int id, IProductService productService) =>
{
    var product = productService.GetProductById(id);
    return product != null ? Results.Ok(product) : Results.NotFound();
});

app.MapPost("/products", (Product product, IProductService productService) =>
{
    productService.AddProduct(product);
    return Results.Created($"/products/{product.Id}", new
    {
        message = "Thêm sản phẩm thành công!",
        data = product
    });
});

app.MapPut("/products/{id}", (int id, Product product, IProductService productService) =>
{
    var updated = productService.UpdateProduct(id, product);
    return updated
        ? Results.Ok(new { message = "Cập nhật sản phẩm thành công!" })
        : Results.NotFound(new { message = "Không tìm thấy sản phẩm!" });
});

app.MapDelete("/products/{id}", (int id, IProductService productService) =>
{
    var deleted = productService.DeleteProduct(id);
    return deleted
        ? Results.Ok(new { message = "Xóa sản phẩm thành công!" })
        : Results.NotFound(new { message = "Không tìm thấy sản phẩm!" });
});

// ===== ORDER ENDPOINTS =====
app.MapGet("/orders", (IOrderService orderService) =>
{
    return Results.Ok(orderService.GetAllOrders());
});

app.MapGet("/orders/{id}", (int id, IOrderService orderService) =>
{
    var order = orderService.GetOrderById(id);
    return order != null ? Results.Ok(order) : Results.NotFound();
});

app.MapPost("/orders", (OrderRequest request, IOrderService orderService) =>
{
    var order = orderService.CreateOrder(request.CustomerName, request.ProductIds);
    return Results.Created($"/orders/{order.Id}", new
    {
        message = "Tạo đơn hàng thành công!",
        data = order
    });
});

app.MapPut("/orders/{id}", (int id, OrderRequest request, IOrderService orderService) =>
{
    var updated = orderService.UpdateOrder(id, request.CustomerName, request.ProductIds);
    return updated
        ? Results.Ok(new { message = "Cập nhật đơn hàng thành công!" })
        : Results.NotFound(new { message = "Không tìm thấy đơn hàng!" });
});

app.MapDelete("/orders/{id}", (int id, IOrderService orderService) =>
{
    var deleted = orderService.DeleteOrder(id);
    return deleted
        ? Results.Ok(new { message = "Xóa đơn hàng thành công!" })
        : Results.NotFound(new { message = "Không tìm thấy đơn hàng!" });
});

app.Run();

// Request model cho orders
public record OrderRequest(string CustomerName, List<int> ProductIds);
