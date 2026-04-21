using Microsoft.EntityFrameworkCore;
using Bai4.Data;
using Bai4.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();

// Fix JSON circular reference
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

var app = builder.Build();

// Global Error Handling
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exceptionHandlerFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
        var exception = exceptionHandlerFeature?.Error;

        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(exception, "Unhandled exception occurred");

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new
        {
            type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
            title = "Internal Server Error",
            status = 500,
            detail = app.Environment.IsDevelopment()
                ? exception?.Message
                : "An error occurred while processing your request.",
            instance = context.Request.Path.ToString()
        };

        await context.Response.WriteAsJsonAsync(problemDetails);
    });
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ========== Customer CRUD Endpoints ==========

// GET: Get all customers
app.MapGet("/api/customers", async (AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Getting all customers");
    var customers = await db.Customers.Include(c => c.Orders).ToListAsync();
    logger.LogInformation("Retrieved {Count} customers", customers.Count);
    return Results.Ok(customers);
});

// GET: Get customer by ID
app.MapGet("/api/customers/{id}", async (int id, AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Getting customer with ID: {Id}", id);
    var customer = await db.Customers.Include(c => c.Orders).FirstOrDefaultAsync(c => c.Id == id);

    if (customer == null)
    {
        logger.LogWarning("Customer with ID: {Id} not found", id);
        return Results.Problem(
            title: "Not Found",
            statusCode: 404,
            detail: $"Customer with ID {id} not found"
        );
    }

    logger.LogInformation("Customer with ID: {Id} retrieved successfully", id);
    return Results.Ok(customer);
});

// POST: Create new customer
app.MapPost("/api/customers", async (Customer customer, AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Creating new customer: {Name}", customer.Name);

    try
    {
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        logger.LogInformation("Customer created with ID: {Id}", customer.Id);
        return Results.Created($"/api/customers/{customer.Id}", customer);
    }
    catch (DbUpdateException ex)
    {
        logger.LogError(ex, "Error creating customer: {Name}", customer.Name);
        return Results.Problem(
            title: "Bad Request",
            statusCode: 400,
            detail: ex.Message
        );
    }
});

// PUT: Update customer
app.MapPut("/api/customers/{id}", async (int id, Customer updatedCustomer, AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Updating customer with ID: {Id}", id);

    try
    {
        var customer = await db.Customers.FindAsync(id);
        if (customer == null)
        {
            logger.LogWarning("Customer with ID: {Id} not found", id);
            return Results.Problem(
                title: "Not Found",
                statusCode: 404,
                detail: $"Customer with ID {id} not found"
            );
        }

        customer.Name = updatedCustomer.Name;
        customer.Email = updatedCustomer.Email;
        customer.Phone = updatedCustomer.Phone;
        customer.Address = updatedCustomer.Address;

        await db.SaveChangesAsync();
        logger.LogInformation("Customer with ID: {Id} updated successfully", id);
        return Results.Ok(customer);
    }
    catch (DbUpdateException ex)
    {
        logger.LogError(ex, "Error updating customer with ID: {Id}", id);
        return Results.Problem(
            title: "Bad Request",
            statusCode: 400,
            detail: ex.Message
        );
    }
});

// DELETE: Delete customer
app.MapDelete("/api/customers/{id}", async (int id, AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Deleting customer with ID: {Id}", id);

    try
    {
        var customer = await db.Customers.FindAsync(id);
        if (customer == null)
        {
            logger.LogWarning("Customer with ID: {Id} not found", id);
            return Results.Problem(
                title: "Not Found",
                statusCode: 404,
                detail: $"Customer with ID {id} not found"
            );
        }

        db.Customers.Remove(customer);
        await db.SaveChangesAsync();
        logger.LogInformation("Customer with ID: {Id} deleted successfully", id);
        return Results.NoContent();
    }
    catch (DbUpdateException ex)
    {
        logger.LogError(ex, "Error deleting customer with ID: {Id}", id);
        return Results.Problem(
            title: "Bad Request",
            statusCode: 400,
            detail: ex.Message
        );
    }
});

// ========== Order CRUD Endpoints ==========

// GET: Get all orders
app.MapGet("/api/orders", async (AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Getting all orders");
    var orders = await db.Orders.Include(o => o.Customer).Include(o => o.OrderItems).ToListAsync();
    logger.LogInformation("Retrieved {Count} orders", orders.Count);
    return Results.Ok(orders);
});

// GET: Get order by ID
app.MapGet("/api/orders/{id}", async (int id, AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Getting order with ID: {Id}", id);
    var order = await db.Orders.Include(o => o.Customer).Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);

    if (order == null)
    {
        logger.LogWarning("Order with ID: {Id} not found", id);
        return Results.Problem(
            title: "Not Found",
            statusCode: 404,
            detail: $"Order with ID {id} not found"
        );
    }

    logger.LogInformation("Order with ID: {Id} retrieved successfully", id);
    return Results.Ok(order);
});

// POST: Create new order
app.MapPost("/api/orders", async (Order order, AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Creating new order for customer ID: {CustomerId}", order.CustomerId);

    using var transaction = await db.Database.BeginTransactionAsync();
    try
    {
        var customer = await db.Customers.FindAsync(order.CustomerId);
        if (customer == null)
        {
            logger.LogWarning("Customer with ID: {CustomerId} not found", order.CustomerId);
            return Results.Problem(
                title: "Bad Request",
                statusCode: 400,
                detail: $"Customer with ID {order.CustomerId} not found"
            );
        }

        db.Orders.Add(order);
        await db.SaveChangesAsync();

        await transaction.CommitAsync();
        logger.LogInformation("Order created with ID: {Id}", order.Id);
        return Results.Created($"/api/orders/{order.Id}", order);
    }
    catch (DbUpdateException ex)
    {
        await transaction.RollbackAsync();
        logger.LogError(ex, "Error creating order, transaction rolled back");
        return Results.Problem(
            title: "Bad Request",
            statusCode: 400,
            detail: ex.Message
        );
    }
});

// PUT: Update order
app.MapPut("/api/orders/{id}", async (int id, Order updatedOrder, AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Updating order with ID: {Id}", id);

    try
    {
        var order = await db.Orders.FindAsync(id);
        if (order == null)
        {
            logger.LogWarning("Order with ID: {Id} not found", id);
            return Results.Problem(
            title: "Not Found",
            statusCode: 404,
            detail: $"Order with ID {id} not found"
        );
        }

        order.Status = updatedOrder.Status;
        order.TotalAmount = updatedOrder.TotalAmount;
        order.Notes = updatedOrder.Notes;

        await db.SaveChangesAsync();
        logger.LogInformation("Order with ID: {Id} updated successfully", id);
        return Results.Ok(order);
    }
    catch (DbUpdateException ex)
    {
        logger.LogError(ex, "Error updating order with ID: {Id}", id);
        return Results.Problem(
            title: "Bad Request",
            statusCode: 400,
            detail: ex.Message
        );
    }
});

// DELETE: Delete order
app.MapDelete("/api/orders/{id}", async (int id, AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Deleting order with ID: {Id}", id);

    using var transaction = await db.Database.BeginTransactionAsync();
    try
    {
        var order = await db.Orders.FindAsync(id);
        if (order == null)
        {
            logger.LogWarning("Order with ID: {Id} not found", id);
            return Results.Problem(
            title: "Not Found",
            statusCode: 404,
            detail: $"Order with ID {id} not found"
        );
        }

        db.Orders.Remove(order);
        await db.SaveChangesAsync();

        await transaction.CommitAsync();
        logger.LogInformation("Order with ID: {Id} deleted successfully (cascade delete OrderItems)", id);
        return Results.NoContent();
    }
    catch (DbUpdateException ex)
    {
        await transaction.RollbackAsync();
        logger.LogError(ex, "Error deleting order with ID: {Id}, transaction rolled back", id);
        return Results.Problem(
            title: "Bad Request",
            statusCode: 400,
            detail: ex.Message
        );
    }
});

// ========== OrderItem CRUD Endpoints ==========

// GET: Get all order items
app.MapGet("/api/orderitems", async (AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Getting all order items");
    var items = await db.OrderItems.Include(i => i.Order).ToListAsync();
    logger.LogInformation("Retrieved {Count} order items", items.Count);
    return Results.Ok(items);
});

// GET: Get order item by ID
app.MapGet("/api/orderitems/{id}", async (int id, AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Getting order item with ID: {Id}", id);
    var item = await db.OrderItems.Include(i => i.Order).FirstOrDefaultAsync(i => i.Id == id);

    if (item == null)
    {
        logger.LogWarning("Order item with ID: {Id} not found", id);
        return Results.Problem(
            title: "Not Found",
            statusCode: 404,
            detail: $"Order item with ID {id} not found"
        );
    }

    logger.LogInformation("Order item with ID: {Id} retrieved successfully", id);
    return Results.Ok(item);
});

// POST: Create new order item
app.MapPost("/api/orderitems", async (OrderItem item, AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Creating new order item for order ID: {OrderId}", item.OrderId);

    try
    {
        var order = await db.Orders.FindAsync(item.OrderId);
        if (order == null)
        {
            logger.LogWarning("Order with ID: {OrderId} not found", item.OrderId);
            return Results.Problem(
                title: "Bad Request",
                statusCode: 400,
                detail: $"Order with ID {item.OrderId} not found"
            );
        }

        db.OrderItems.Add(item);
        await db.SaveChangesAsync();
        logger.LogInformation("Order item created with ID: {Id}", item.Id);
        return Results.Created($"/api/orderitems/{item.Id}", item);
    }
    catch (DbUpdateException ex)
    {
        logger.LogError(ex, "Error creating order item");
        return Results.Problem(
            title: "Bad Request",
            statusCode: 400,
            detail: ex.Message
        );
    }
});

// PUT: Update order item
app.MapPut("/api/orderitems/{id}", async (int id, OrderItem updatedItem, AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Updating order item with ID: {Id}", id);

    try
    {
        var item = await db.OrderItems.FindAsync(id);
        if (item == null)
        {
            logger.LogWarning("Order item with ID: {Id} not found", id);
            return Results.Problem(
            title: "Not Found",
            statusCode: 404,
            detail: $"Order item with ID {id} not found"
        );
        }

        item.ProductName = updatedItem.ProductName;
        item.Quantity = updatedItem.Quantity;
        item.UnitPrice = updatedItem.UnitPrice;
        item.TotalPrice = updatedItem.TotalPrice;

        await db.SaveChangesAsync();
        logger.LogInformation("Order item with ID: {Id} updated successfully", id);
        return Results.Ok(item);
    }
    catch (DbUpdateException ex)
    {
        logger.LogError(ex, "Error updating order item with ID: {Id}", id);
        return Results.Problem(
            title: "Bad Request",
            statusCode: 400,
            detail: ex.Message
        );
    }
});

// DELETE: Delete order item
app.MapDelete("/api/orderitems/{id}", async (int id, AppDbContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Deleting order item with ID: {Id}", id);

    try
    {
        var item = await db.OrderItems.FindAsync(id);
        if (item == null)
        {
            logger.LogWarning("Order item with ID: {Id} not found", id);
            return Results.Problem(
            title: "Not Found",
            statusCode: 404,
            detail: $"Order item with ID {id} not found"
        );
        }

        db.OrderItems.Remove(item);
        await db.SaveChangesAsync();
        logger.LogInformation("Order item with ID: {Id} deleted successfully", id);
        return Results.NoContent();
    }
    catch (DbUpdateException ex)
    {
        logger.LogError(ex, "Error deleting order item with ID: {Id}", id);
        return Results.Problem(
            title: "Bad Request",
            statusCode: 400,
            detail: ex.Message
        );
    }
});

app.Run();
