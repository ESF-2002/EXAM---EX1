# EcommerceApi

API REST pour un projet e-commerce

Ce projet contient :

- `EcommerceApi/` : projet ASP.NET Core minimal API.
- `EcommerceApi.Tests/` : tests unitaires xUnit pour valider les règles métier.

Fonctionnalités principales :

- Service singleton `ProductService` qui stocke 5 produits en mémoire (id 1..5) avec `price` et `stock`.
- `GET /products` : retourne la liste des produits.
- `POST /orders` : créer une commande. Valide l'existence des produits, leur stock, applique remises produit (>5 => -10%), remise automatique de commande (>=100 => 5%), et codes promo `DISCOUNT10` / `DISCOUNT20` (conditions : pré-subtotal >= 50). Retourne `400` avec un tableau `errors` en cas d'erreurs.

Format JSON (exemples)

- GET /products -> renvoie :

```json
[
  { "id": 1, "name": "Produit A", "price": 10.0, "stock": 20 },
  ...
]
```

- POST /orders (exemple)

```json
{
  "products": [ { "id": 1, "quantity": 3 } ],
  "promoCode": "DISCOUNT10"
}
```

Réponse (succès) :

```json
{
  "products": [ { "id":1, "name":"Produit A", "quantity":3, "pricePerUnit":10.0, "total":30.0 } ],
  "discounts": [ { "type":"promo", "value": 3.0 } ],
  "total": 27.0
}
```

Comment exécuter (PowerShell)

1. Restore & build

```powershell
cd 'C:\Users\User1\exam - Ex1'
dotnet restore
dotnet build
```

2. Lancer les tests

```powershell
dotnet test EcommerceApi.Tests\EcommerceApi.Tests.csproj --logger "console;verbosity=minimal"
```

3. Démarrer l'API

```powershell
cd 'C:\Users\User1\exam - Ex1\EcommerceApi'
$Env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --urls "http://localhost:5000"
```

4. Tester les endpoints (PowerShell)

- GET /products

```powershell
Invoke-RestMethod -Method Get -Uri 'http://localhost:5000/products' | ConvertTo-Json -Depth 5
```

- POST /orders

```powershell
$body = @{ products = @(@{ id = 1; quantity = 3 }); promoCode = 'DISCOUNT10' } | ConvertTo-Json -Depth 5
Invoke-RestMethod -Method Post -Uri 'http://localhost:5000/orders' -ContentType 'application/json' -Body $body | ConvertTo-Json -Depth 5
```

Dépannage

- Si `dotnet run` échoue avec `address already in use`, trouvez quel PID écoute sur le port et arrêtez-le :

```powershell
netstat -ano | findstr ":5000"
Stop-Process -Id <PID> -Force
```
