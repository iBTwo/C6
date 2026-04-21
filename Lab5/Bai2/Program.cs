using System.Text.RegularExpressions;
using Ganss.Xss;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// In-memory storage
var contentStore = new List<ContentItem>();

// POST /register - Dang ky user voi validation
app.MapPost("/register", (RegisterRequest request) =>
{
    var errors = new List<string>();

    // Validate Username: 3-20 ky tu, chi cho phep chu cai va so
    if (string.IsNullOrWhiteSpace(request.Username))
        errors.Add("Username khong duoc de trong.");
    else if (!Regex.IsMatch(request.Username, @"^[a-zA-Z0-9]{3,20}$"))
        errors.Add("Username phai tu 3-20 ky tu, chi chua chu cai va so.");

    // Validate Password: >= 8 ky tu, co chu hoa, so, ky tu dac biet
    if (string.IsNullOrWhiteSpace(request.Password))
        errors.Add("Password khong duoc de trong.");
    else
    {
        if (request.Password.Length < 8)
            errors.Add("Password phai co it nhat 8 ky tu.");
        if (!Regex.IsMatch(request.Password, @"[A-Z]"))
            errors.Add("Password phai co it nhat 1 chu hoa.");
        if (!Regex.IsMatch(request.Password, @"[0-9]"))
            errors.Add("Password phai co it nhat 1 chu so.");
        if (!Regex.IsMatch(request.Password, @"[^a-zA-Z0-9]"))
            errors.Add("Password phai co it nhat 1 ky tu dac biet.");
    }

    // Validate Email
    if (string.IsNullOrWhiteSpace(request.Email))
        errors.Add("Email khong duoc de trong.");
    else if (!Regex.IsMatch(request.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        errors.Add("Email khong dung dinh dang.");

    if (errors.Count > 0)
        return Results.BadRequest(new { message = "Validation that bai", errors });

    return Results.Ok(new { message = "Dang ky thanh cong", user = new { request.Username, request.Email } });
});

// POST /content - Nhan HTML input va sanitize truoc khi luu
app.MapPost("/content", (ContentRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.HtmlContent))
        return Results.BadRequest(new { message = "HtmlContent khong duoc de trong." });

    var sanitizer = new HtmlSanitizer();
    var sanitizedHtml = sanitizer.Sanitize(request.HtmlContent);

    var item = new ContentItem
    {
        Id = contentStore.Count + 1,
        OriginalContent = request.HtmlContent,
        SanitizedContent = sanitizedHtml
    };
    contentStore.Add(item);

    return Results.Ok(new
    {
        message = "Luu content thanh cong",
        item.Id,
        original = item.OriginalContent,
        sanitized = item.SanitizedContent
    });
});

app.Run();

// Models
public record RegisterRequest(string Username, string Password, string Email);
public record ContentRequest(string HtmlContent);

public class ContentItem
{
    public int Id { get; set; }
    public string OriginalContent { get; set; } = "";
    public string SanitizedContent { get; set; } = "";
}
