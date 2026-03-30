using Microsoft.EntityFrameworkCore;
using CatsApi.Data;
using CatsApi.Models;
using CatsApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseInMemoryDatabase("CatsDb"));

builder.Services.AddHostedService<RandomCatService>();

var app = builder.Build();

// Global error handling
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        context.Response.StatusCode = 500;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

// Endpoints
app.MapGet("/api/v1/cats", async (AppDbContext db, int? limit, int? offset, string? name) =>
{
    var query = db.Cats.AsQueryable();

    if (!string.IsNullOrEmpty(name))
        query = query.Where(c => c.Name.Contains(name));

    var result = await query
        .Skip(offset ?? 0)
        .Take(limit ?? 10)
        .ToListAsync();

    return Results.Ok(result);
});

app.MapGet("/api/v1/cats/{id}", async (AppDbContext db, int id) =>
{
    var cat = await db.Cats.FindAsync(id);
    return cat is null ? Results.NotFound() : Results.Ok(cat);
});

app.MapPost("/api/v1/cats", async (AppDbContext db, Cat cat) =>
{
    db.Cats.Add(cat);
    await db.SaveChangesAsync();
    return Results.Created($"/api/v1/cats/{cat.Id}", cat);
});

app.MapPut("/api/v1/cats/{id}", async (AppDbContext db, int id, Cat updated) =>
{
    var cat = await db.Cats.FindAsync(id);
    if (cat is null) return Results.NotFound();

    cat.Name = updated.Name;
    cat.Age = updated.Age;

    await db.SaveChangesAsync();
    return Results.Ok(cat);
});

app.MapDelete("/api/v1/cats/{id}", async (AppDbContext db, int id) =>
{
    var cat = await db.Cats.FindAsync(id);
    if (cat is null) return Results.NotFound();

    db.Cats.Remove(cat);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
