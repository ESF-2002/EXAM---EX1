using EcommerceApi.Models;
using EcommerceApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "EcommerceApi",
        Version = "v1",
        Description = "API e-commerce minimal (produits, commandes)"
    });

    var xmlFile = System.IO.Path.ChangeExtension(System.Reflection.Assembly.GetExecutingAssembly().Location, ".xml");
    if (System.IO.File.Exists(xmlFile))
    {
        options.IncludeXmlComments(xmlFile);
    }
});

builder.Services.AddDbContext<EcommerceApi.Data.EcommerceDbContext>(options =>
    options.UseInMemoryDatabase("EcommerceDb"));

builder.Services.AddScoped<IProductService, EfProductService>();


builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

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
.WithOpenApi(operation =>
{
    operation.Summary = "Récupère la liste des produits";
    operation.Description = "Retourne tous les produits disponibles avec leur prix et stock";
    return operation;
});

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
.WithOpenApi(operation =>
{
    operation.Summary = "Créer une commande";
    operation.Description = "Crée une commande à partir d'un JSON contenant la liste des produits et un code promo optionnel";

    // Document request body schema using OrderRequest
    operation.RequestBody = new Microsoft.OpenApi.Models.OpenApiRequestBody
    {
        Content =
        {
            ["application/json"] = new Microsoft.OpenApi.Models.OpenApiMediaType
            {
                Schema = new Microsoft.OpenApi.Models.OpenApiSchema { Reference = new Microsoft.OpenApi.Models.OpenApiReference { Type = Microsoft.OpenApi.Models.ReferenceType.Schema, Id = nameof(OrderRequest) } }
            }
        }
    };

    // Document success response
    operation.Responses["200"] = new Microsoft.OpenApi.Models.OpenApiResponse { Description = "OK" };
    operation.Responses["400"] = new Microsoft.OpenApi.Models.OpenApiResponse { Description = "Bad Request - validation errors" };

    return operation;
});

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
    // Resolve scoped services from a created scope (avoid resolving scoped service from root)
    using var scope = app.Services.CreateScope();
    var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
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

public partial class Program { }
