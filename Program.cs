using Microsoft.EntityFrameworkCore;
using GuineaFootballClub.Api.Data;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ── Services ─────────────────────────────────────────────────────────────────

builder.Services.AddControllers();

// SQLite via EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=guinea_football_club.db"));

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Guinea Football Club API",
        Version = "v1",
        Description = "API backend pour le site Guinea Football Club (JAG & Atlético de Colèah)",
        Contact = new OpenApiContact { Name = "Guinea Football Club" }
    });
});

// CORS — autorise le frontend Next.js
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy
            .WithOrigins(
                "http://localhost:3000",
                "http://localhost:3001",
                "https://jag-acc.vercel.app")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

// ── Appliquer les migrations et le seed au démarrage ─────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// ── Pipeline HTTP ─────────────────────────────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Guinea Football Club API v1");
    c.RoutePrefix = string.Empty; // Swagger à la racine : http://localhost:5000/
});

app.UseCors("Frontend");

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();
