using Bai3.Data;
using Bai3.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});
builder.Services.AddControllers();
builder.Services.AddDbContext<BlogContext>(options =>
    options.UseInMemoryDatabase("BlogDb"));
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BlogContext>();

    context.Posts.AddRange(
        new Post
        {
            Title = "Giới thiệu ASP.NET Core",
            Content = "ASP.NET Core là framework mã nguồn mở để xây dựng ứng dụng web.",
            Comments = new List<Comment>
            {
                new Comment { Author = "Nguyen Van A", Text = "Bài viết rất hữu ích!" },
                new Comment { Author = "Tran Thi B", Text = "Cảm ơn tác giả." }
            }
        },
        new Post
        {
            Title = "Entity Framework Core cơ bản",
            Content = "EF Core là ORM phổ biến nhất trong hệ sinh thái .NET.",
            Comments = new List<Comment>
            {
                new Comment { Author = "Le Van C", Text = "Mình đang học EF Core, bài này dễ hiểu." }
            }
        },
        new Post
        {
            Title = "Vue.js và .NET",
            Content = "Kết hợp Vue.js frontend với .NET backend để tạo ứng dụng fullstack.",
            Comments = new List<Comment>()
        }
    );

    context.SaveChanges();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
