using Bai1;

var builder = WebApplication.CreateBuilder(args);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// In-memory storage for todos
var todos = new List<Todo>
{
    new Todo { Id = 1, Title = "Học ASP.NET Core Minimal API", IsCompleted = false },
    new Todo { Id = 2, Title = "Làm bài tập Lab 2", IsCompleted = false },
    new Todo { Id = 3, Title = "Đọc tài liệu về Record và Class", IsCompleted = true },
    new Todo { Id = 4, Title = "Tạo project To-Do List", IsCompleted = true },
    new Todo { Id = 5, Title = "Test các API endpoints", IsCompleted = false }
};
var nextId = 6;

// GET /todos - Get all todos
app.MapGet("/todos", () =>
{
    return Results.Ok(todos);
});

// GET /todos/{id} - Get todo by id
app.MapGet("/todos/{id}", (int id) =>
{
    var todo = todos.FirstOrDefault(t => t.Id == id);
    if (todo == null)
    {
        return Results.NotFound(new { message = "Todo not found" });
    }
    return Results.Ok(todo);
});

// POST /todos - Create new todo
app.MapPost("/todos", (TodoCreateRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest(new { message = "Title is required" });
    }

    var todo = new Todo
    {
        Id = nextId++,
        Title = request.Title,
        IsCompleted = false
    };

    todos.Add(todo);
    return Results.Created($"/todos/{todo.Id}", todo);
});

// PUT /todos/{id} - Update todo completion status
app.MapPut("/todos/{id}", (int id, TodoUpdateRequest request) =>
{
    var todo = todos.FirstOrDefault(t => t.Id == id);
    if (todo == null)
    {
        return Results.NotFound(new { message = "Todo not found" });
    }

    todo.IsCompleted = request.IsCompleted;
    return Results.Ok(todo);
});

// DELETE /todos/{id} - Delete todo by id
app.MapDelete("/todos/{id}", (int id) =>
{
    var todo = todos.FirstOrDefault(t => t.Id == id);
    if (todo == null)
    {
        return Results.NotFound(new { message = "Todo not found" });
    }

    todos.Remove(todo);
    return Results.NoContent();
});

app.Run();

// Request DTOs
public record TodoCreateRequest(string Title);
public record TodoUpdateRequest(bool IsCompleted);
