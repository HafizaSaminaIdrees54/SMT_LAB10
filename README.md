# SMT_LAB10

ASP.NET Core product management API for the lab presentation.

## Run in Visual Studio

1. Open `SMT_LAB10.sln` in Visual Studio 2026 (version 18) or newer.
2. Select `SMT_LAB10` as the startup project.
3. Press **F5** or **Ctrl+F5**. Visual Studio restores/builds using the installed .NET 10 SDK.
4. Open the displayed local URL. `/` shows the API name and `/WeatherForecast` returns a sample response.

## Product API

- `GET /api/products` — list products
- `GET /api/products/{id}` — get one product
- `POST /api/products` — create a product with form fields and a required image (`photo`)
- `PUT /api/products/{id}` — update product fields, optionally replacing its image
- `DELETE /api/products/{id}` — delete a product

Product data is saved in `SMT_LAB10/App_Data/products.json`; uploaded images are saved in `SMT_LAB10/wwwroot/uploads`. No database server or extra NuGet packages are needed.

## Run from a terminal

```powershell
dotnet run --project .\SMT_LAB10\SMT_LAB10.csproj
```

