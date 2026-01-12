using EcommerceApi.Models;
using EcommerceApi.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

// Always expose a plain-text root useful in terminal (no dependency on browser)
app.MapGet("/", (IProductService ps) =>
{
    var products = ps.GetAllProducts();
    var sb = new System.Text.StringBuilder();
    sb.AppendLine("Ecommerce API - endpoints disponibles :");
    sb.AppendLine("GET  /products    -> liste des produits");
    sb.AppendLine("POST /orders      -> créer une commande (JSON)");
    sb.AppendLine();
    foreach (var p in products)
    {
        sb.AppendLine($"- id: {p.Id}, name: {p.Name}, price: {p.Price}, stock: {p.Stock}");
    }

    return Results.Text(sb.ToString(), "text/plain");
})
.WithName("RootInfo");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// GET /products - Liste des produits
app.MapGet("/products", (IProductService productService) =>
{
    var products = productService.GetAllProducts();
    return Results.Ok(products);
})
.WithName("GetProducts")
.WithOpenApi();

// POST /orders - Créer une commande
app.MapPost("/orders", async ([FromBody] OrderRequest request, IOrderService orderService) =>
{
    var result = await orderService.CreateOrder(request);
    
    if (!result.IsSuccess)
    {
        return Results.BadRequest(new { errors = result.Errors });
    }
    
    return Results.Ok(result.OrderResponse);
})
.WithName("CreateOrder")
.WithOpenApi();

// Provide a browser-friendly GET /orders to explain the API (POST /orders is the actual endpoint)
app.MapGet("/orders", (HttpRequest req) =>
{
    var sb = new System.Text.StringBuilder();
    sb.AppendLine("Endpoint POST /orders (utiliser POST avec un JSON pour créer une commande)");
    sb.AppendLine("Exemple JSON (POST body):");
    sb.AppendLine("{\"products\":[{\"id\":1,\"quantity\":3}],\"promoCode\":\"DISCOUNT10\"}");
    sb.AppendLine();
    sb.AppendLine("Remarques:");
    sb.AppendLine("- Ce endpoint accepte uniquement POST pour créer des commandes. Si vous ouvrez /orders dans un navigateur (GET) vous recevrez normalement une erreur 405.");
    sb.AppendLine("- Utilisez curl ou PowerShell Invoke-RestMethod pour envoyer une requête POST.");
    return Results.Text(sb.ToString(), "text/plain");
})
.WithName("OrdersInfo");

// Print info into the terminal at startup so the user sees everything in console
try
{
    var productService = app.Services.GetRequiredService<IProductService>();
    var products = productService.GetAllProducts();

    Console.WriteLine("------------------------------");
    Console.WriteLine("Ecommerce API - démarrage");
    Console.WriteLine("Endpoints disponibles : GET /products, POST /orders");
    Console.WriteLine();
    Console.WriteLine("Produits en mémoire :");
    foreach (var p in products)
    {
        Console.WriteLine($"- id: {p.Id}, name: {p.Name}, price: {p.Price}, stock: {p.Stock}");
    }
    Console.WriteLine();
    Console.WriteLine("Pour tester depuis le terminal (PowerShell) :");
    Console.WriteLine("1) GET produits -> Invoke-RestMethod -Method Get -Uri 'http://localhost:5000/products'");
    Console.WriteLine("2) POST commande -> utilisez ConvertTo-Json pour créer le body puis Invoke-RestMethod -Method Post -Uri 'http://localhost:5000/orders' -ContentType 'application/json' -Body $body");
    Console.WriteLine("Exemple body PowerShell: $body = @{ products = @(@{ id = 1; quantity = 3 }); promoCode = 'DISCOUNT10' } | ConvertTo-Json -Depth 5");
    Console.WriteLine("------------------------------");
}
catch (Exception ex)
{
    Console.WriteLine("Impossible d'afficher la liste des produits au démarrage : " + ex.Message);
}

app.Run();

// Rendre Program accessible pour les tests
public partial class Program { }
