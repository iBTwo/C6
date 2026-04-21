
using Bai1;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Serilog;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .Build())
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Use Serilog for logging
builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Add ProblemDetails support
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Global Error Handling Middleware
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exceptionHandlerFeature = context.Features.Get<IExceptionHandlerFeature>();
        var exception = exceptionHandlerFeature?.Error;

        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(exception, "An unhandled exception occurred");

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        var problemDetails = new
        {
            type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
            title = "Internal Server Error",
            status = 500,
            detail = app.Environment.IsDevelopment()
                ? exception?.Message
                : "An error occurred while processing your request.",
            instance = context.Request.Path
        };

        await context.Response.WriteAsJsonAsync(problemDetails);
    });
});

app.UseHttpsRedirection();

app.UseAuthorization();

// POST /products - Tạo sản phẩm mới
app.MapPost("/products", async (Product product, AppDbContext db, ILogger<Program> logger) =>
{
    try
    {
        // Validation
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            logger.LogWarning("POST /products: Product name is required");
            return Results.Problem(
                title: "Bad Request",
                detail: "Product name is required",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        if (product.Price < 0)
        {
            logger.LogWarning("POST /products: Product price cannot be negative");
            return Results.Problem(
                title: "Bad Request",
                detail: "Product price cannot be negative",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        db.Products.Add(product);
        await db.SaveChangesAsync();

        logger.LogInformation("POST /products: Product created with ID {ProductId}", product.Id);
        return Results.Created($"/products/{product.Id}", product);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error creating product");
        return Results.Problem(
            title: "Internal Server Error",
            detail: "An error occurred while creating the product",
            statusCode: StatusCodes.Status500InternalServerError
        );
    }
});

// GET /products - Lấy danh sách tất cả sản phẩm
app.MapGet("/products", async (AppDbContext db, ILogger<Program> logger) =>
{
    try
    {
        logger.LogInformation("GET /products: Fetching all products");
        var products = await db.Products.ToListAsync();
        return Results.Ok(products);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error fetching products");
        return Results.Problem(
            title: "Internal Server Error",
            detail: "An error occurred while fetching products",
            statusCode: StatusCodes.Status500InternalServerError
        );
    }
});

// GET /products/{id} - Lấy thông tin sản phẩm theo ID
app.MapGet("/products/{id}", async (int id, AppDbContext db, ILogger<Program> logger) =>
{
    try
    {
        logger.LogInformation("GET /products/{ProductId}: Fetching product", id);

        var product = await db.Products.FindAsync(id);

        if (product is null)
        {
            logger.LogWarning("GET /products/{ProductId}: Product not found", id);
            return Results.Problem(
                title: "Not Found",
                detail: $"Product with ID {id} was not found",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        return Results.Ok(product);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error fetching product with ID {ProductId}", id);
        return Results.Problem(
            title: "Internal Server Error",
            detail: "An error occurred while fetching the product",
            statusCode: StatusCodes.Status500InternalServerError
        );
    }
});

// PUT /products/{id} - Cập nhật thông tin sản phẩm
app.MapPut("/products/{id}", async (int id, Product updatedProduct, AppDbContext db, ILogger<Program> logger) =>
{
    try
    {
        logger.LogInformation("PUT /products/{ProductId}: Updating product", id);

        // Validation
        if (string.IsNullOrWhiteSpace(updatedProduct.Name))
        {
            logger.LogWarning("PUT /products/{ProductId}: Product name is required", id);
            return Results.Problem(
                title: "Bad Request",
                detail: "Product name is required",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        if (updatedProduct.Price < 0)
        {
            logger.LogWarning("PUT /products/{ProductId}: Product price cannot be negative", id);
            return Results.Problem(
                title: "Bad Request",
                detail: "Product price cannot be negative",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        var product = await db.Products.FindAsync(id);

        if (product is null)
        {
            logger.LogWarning("PUT /products/{ProductId}: Product not found", id);
            return Results.Problem(
                title: "Not Found",
                detail: $"Product with ID {id} was not found",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        product.Name = updatedProduct.Name;
        product.Description = updatedProduct.Description;
        product.Price = updatedProduct.Price;

        await db.SaveChangesAsync();

        logger.LogInformation("PUT /products/{ProductId}: Product updated successfully", id);
        return Results.Ok(product);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error updating product with ID {ProductId}", id);
        return Results.Problem(
            title: "Internal Server Error",
            detail: "An error occurred while updating the product",
            statusCode: StatusCodes.Status500InternalServerError
        );
    }
});

// DELETE /products/{id} - Xóa sản phẩm
app.MapDelete("/products/{id}", async (int id, AppDbContext db, ILogger<Program> logger) =>
{
    try
    {
        logger.LogInformation("DELETE /products/{ProductId}: Deleting product", id);

        var product = await db.Products.FindAsync(id);

        if (product is null)
        {
            logger.LogWarning("DELETE /products/{ProductId}: Product not found", id);
            return Results.Problem(
                title: "Not Found",
                detail: $"Product with ID {id} was not found",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        db.Products.Remove(product);
        await db.SaveChangesAsync();

        logger.LogInformation("DELETE /products/{ProductId}: Product deleted successfully", id);
        return Results.NoContent();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error deleting product with ID {ProductId}", id);
        return Results.Problem(
            title: "Internal Server Error",
            detail: "An error occurred while deleting the product",
            statusCode: StatusCodes.Status500InternalServerError
        );
    }
});

try
{
    Log.Information("Starting web application");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
