using MiniBlog.Components;
using MiniBlog.Models;
using MiniBlog.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Razor Components (interactive server mode)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Singleton store for posts
builder.Services.AddSingleton<IPostStore, PostStore>();

// HttpClient for API calls
builder.Services.AddScoped(sp =>
    new HttpClient { BaseAddress = new Uri("http://localhost:5260/") });

var app = builder.Build();

// HTTPS, static files, etc.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// API endpoints
app.MapGet("/api/posts", (IPostStore store) => store.All()).DisableAntiforgery();
app.MapPost("/api/posts", (IPostStore store, CreatePostRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Title))
        return Results.BadRequest("Title required");

    var post = store.Add(req.Title, req.Content ?? "");
    return Results.Created($"/api/posts/{post.Id}", post);
}).DisableAntiforgery();

app.MapDelete("/api/posts/{id:guid}", (IPostStore store, Guid id) =>
    store.Delete(id) ? Results.NoContent() : Results.NotFound()).DisableAntiforgery();

// Map the Blazor root component
app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();
