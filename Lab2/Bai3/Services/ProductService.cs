using Bai3.Models;

namespace Bai3.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 1500.00m },
        new Product { Id = 2, Name = "Mouse", Price = 25.00m },
        new Product { Id = 3, Name = "Keyboard", Price = 75.00m },
        new Product { Id = 4, Name = "Monitor", Price = 300.00m },
        new Product { Id = 5, Name = "Headphones", Price = 50.00m }
    };

    public List<Product> GetAllProducts() => _products;

    public Product? GetProductById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public void AddProduct(Product product)
    {
        product.Id = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
        _products.Add(product);
    }

    public bool UpdateProduct(int id, Product product)
    {
        var existingProduct = GetProductById(id);
        if (existingProduct == null)
            return false;

        existingProduct.Name = product.Name;
        existingProduct.Price = product.Price;
        return true;
    }

    public bool DeleteProduct(int id)
    {
        var product = GetProductById(id);
        if (product == null)
            return false;

        _products.Remove(product);
        return true;
    }
}
