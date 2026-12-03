using System.Text.Json;
using SMT_LAB10.Models;

namespace SMT_LAB10;

public sealed class ProductStore
{
    private readonly object _sync = new();
    private readonly string _filePath;
    private readonly List<Product> _products;
    private int _nextId;

    public ProductStore(IWebHostEnvironment environment)
    {
        var dataDirectory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "products.json");
        _products = File.Exists(_filePath)
            ? JsonSerializer.Deserialize<List<Product>>(File.ReadAllText(_filePath)) ?? []
            : [];
        _nextId = _products.Count == 0 ? 1 : _products.Max(product => product.Id) + 1;
    }

    public List<Product> GetAll()
    {
        lock (_sync) return [.. _products];
    }

    public Product? Get(int id)
    {
        lock (_sync) return _products.FirstOrDefault(product => product.Id == id);
    }

    public Product Add(Product product)
    {
        lock (_sync)
        {
            product.Id = _nextId++;
            _products.Add(product);
            Save();
            return product;
        }
    }

    public bool Update(Product product)
    {
        lock (_sync)
        {
            var index = _products.FindIndex(item => item.Id == product.Id);
            if (index < 0) return false;
            _products[index] = product;
            Save();
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_sync)
        {
            var product = _products.FirstOrDefault(item => item.Id == id);
            if (product is null) return false;
            _products.Remove(product);
            Save();
            return true;
        }
    }

    private void Save() => File.WriteAllText(_filePath, JsonSerializer.Serialize(_products, new JsonSerializerOptions { WriteIndented = true }));
}
