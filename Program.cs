using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Registrar el contexto de base de datos con PostgreSQL (Npgsql)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// RECOMENDACIÓN SOLID (SRP): Este middleware tiene una única responsabilidad:
// medir el tiempo de ejecución de cada petición HTTP y añadir cabecera de rastreo.
// Ayuda a la escalabilidad (ODS 9) al detectar cuellos de botella temprano.
app.Use(async (context, next) =>
{
    var timer = Stopwatch.StartNew();
    context.Response.Headers.Append("X-Server-Performance", "Tracking");

    await next();

    timer.Stop();
    var elapsedMs = timer.ElapsedMilliseconds;
    Console.WriteLine($"[MONITOR] {context.Request.Method} {context.Request.Path} - {elapsedMs}ms");
});

// SITEMAP DINÁMICO (ODS 9): Genera el mapa del sitio XML al vuelo para buscadores
// sin depender de un archivo estático, mejorando la indexación y visibilidad web.
app.Map("/sitemap.xml", appBuilder =>
{
    appBuilder.Run(async context =>
    {
        context.Response.ContentType = "application/xml; charset=utf-8";

        var sitemapContent = """
            <?xml version="1.0" encoding="UTF-8"?>
            <urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9"> <url>
                <loc>https://laeconomica.com/</loc>
                <priority>1.0</priority></url><url>
                <loc>https://laeconomica.com/Productos</loc>
                <priority>0.8</priority></url><url>
                <loc>https://laeconomica.com/promociones-del-mes/barrio-norte</loc>
                <priority>0.9</priority></url>
            </urlset>
            """;

        await context.Response.WriteAsync(sitemapContent);
    });
});

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();