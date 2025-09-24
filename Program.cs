var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();

// Serve favicon.ico by rewriting to our SVG icon to avoid 404s
app.MapGet("/favicon.ico", (IWebHostEnvironment env) =>
{
    var path = Path.Combine(env.WebRootPath ?? "wwwroot", "favicon.svg");
    return Results.File(path, "image/svg+xml");
});

app.Run();

