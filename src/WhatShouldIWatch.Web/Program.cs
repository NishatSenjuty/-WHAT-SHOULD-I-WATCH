// The Web project serves the static frontend and forwards /api/* to the API with YARP.
// The browser sees a single origin, so the API's HttpOnly auth cookie works without CORS,
// and the TMDB credentials stay on the API server.

// appsettings.Development.json lets the proxy accept the local dev certificate of the API
// (on Linux/macOS it is often untrusted). Production config never sets that flag.

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

// Basic security headers for every static response.
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Content-Type-Options"] = "nosniff";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    headers["X-Frame-Options"] = "DENY";
    headers["Content-Security-Policy"] =
        "default-src 'self'; " +
        "img-src 'self' data: https://image.tmdb.org; " +
        "script-src 'self' https://cdn.jsdelivr.net https://code.jquery.com https://cdnjs.cloudflare.com; " +
        "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://cdnjs.cloudflare.com https://fonts.googleapis.com; " +
        "font-src 'self' https://cdnjs.cloudflare.com https://fonts.gstatic.com; " +
        "frame-src https://www.youtube-nocookie.com; " +
        "connect-src 'self'";
    await next();
});

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // HTML always revalidates so new deployments show up; assets can be cached briefly.
        var isHtml = ctx.File.Name.EndsWith(".html", StringComparison.OrdinalIgnoreCase);
        ctx.Context.Response.Headers.CacheControl = isHtml ? "no-cache" : "public,max-age=3600";
    },
});

// Routing runs after static files, so the fallback below never hides index.html at "/".
app.UseRouting();

app.MapReverseProxy();

// Unknown non-API paths fall back to a friendly 404 page.
app.MapFallback(async context =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }
    context.Response.StatusCode = StatusCodes.Status404NotFound;
    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.SendFileAsync(Path.Combine(app.Environment.WebRootPath, "404.html"));
});

app.Run();
