using SMT_LAB10;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<ProductStore>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Ok(new
{
    name = "SMT_LAB10 Product Management API",
    endpoints = new[] { "/api/products", "/WeatherForecast" }
}));

app.Run();

