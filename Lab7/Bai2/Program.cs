using Bai2.Data;
using Bai2.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});
builder.Services.AddControllers();
builder.Services.AddDbContext<OrderContext>(options =>
    options.UseInMemoryDatabase("OrderDb"));
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<OrderContext>();

    context.Orders.AddRange(
        new Order
        {
            CustomerName = "Nguyen Van A",
            OrderDate = new DateTime(2026, 4, 1),
            Items = new List<OrderItem>
            {
                new OrderItem { ProductId = 1, Quantity = 2 },
                new OrderItem { ProductId = 3, Quantity = 1 }
            }
        },
        new Order
        {
            CustomerName = "Tran Thi B",
            OrderDate = new DateTime(2026, 4, 10),
            Items = new List<OrderItem>
            {
                new OrderItem { ProductId = 2, Quantity = 5 },
                new OrderItem { ProductId = 4, Quantity = 3 },
                new OrderItem { ProductId = 5, Quantity = 1 }
            }
        },
        new Order
        {
            CustomerName = "Le Van C",
            OrderDate = new DateTime(2026, 4, 20),
            Items = new List<OrderItem>
            {
                new OrderItem { ProductId = 1, Quantity = 10 }
            }
        }
    );

    context.SaveChanges();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
