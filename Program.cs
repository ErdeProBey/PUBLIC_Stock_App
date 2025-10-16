using System;
using PokeTradeTrackerWeb;
using PokeTradeTrackerWeb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add Razor Pages
builder.Services.AddRazorPages();

// ✅ Add database context
builder.Services.AddDbContext<TradeContext>();

// ✅ Add API Explorer (for Swagger or API discovery)
builder.Services.AddEndpointsApiExplorer();

// ✅ Enable CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// ✅ Enable middleware
app.UseCors();


app.UseStaticFiles();
app.UseRouting();

// ✅ Map API endpoints
app.MapGet("/api/voorraad", async (TradeContext db) =>
    await db.ProductInkopen.Include(pi => pi.Product).ToListAsync());

app.MapGet("/api/producten", async (TradeContext db) =>
    await db.Products.ToListAsync());

app.MapGet("/api/inkoop", async (TradeContext db) =>
    await db.ProductInkopen
        .Include(pi => pi.Product)
        .Include(pi => pi.Website)
        .ToListAsync());

app.MapGet("/api/verkoop", async (TradeContext db) =>
    await db.ProductVerkopen
        .Include(pv => pv.Product)
        .ToListAsync());

app.MapGet("/api/websites", async (TradeContext db) =>
    await db.Websites.ToListAsync());

app.MapGet("/api/paymentmethods", async (TradeContext db) =>
    await db.PaymentMethods.ToListAsync());

app.MapGet("/api/emails", async (TradeContext db) =>
    await db.Emails.ToListAsync());

app.MapGet("/api/addresses", async (TradeContext db) =>
    await db.Addresses.ToListAsync());

// ✅ Map Razor Pages
app.MapRazorPages();

// ✅ Root URL to Index page (optional: only if you want a custom redirect)
app.MapGet("/", context =>
{
    context.Response.Redirect("/Index");
    return Task.CompletedTask;
});

app.Run();
