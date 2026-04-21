using Bai2.Models;

namespace Bai2.Services
{
    public class ProductService : IProductService
    {
        private readonly List<Product> _products = new List<Product>();
        private int _nextId = 1;

        public ProductService()
        {
            // Khởi tạo một số sản phẩm mẫu
            _products.Add(new Product { Id = _nextId++, Name = "Laptop", Price = 15000000 });
            _products.Add(new Product { Id = _nextId++, Name = "Mouse", Price = 200000 });
            _products.Add(new Product { Id = _nextId++, Name = "Keyboard", Price = 500000 });
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _products;
        }

        public Product? GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public Product AddProduct(Product product)
        {
            product.Id = _nextId++;
            _products.Add(product);
            return product;
        }

        public Product? UpdateProduct(int id, Product product)
        {
            var existingProduct = _products.FirstOrDefault(p => p.Id == id);
            if (existingProduct == null)
            {
                return null;
            }

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            return existingProduct;
        }

        public bool DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return false;
            }

            _products.Remove(product);
            return true;
        }
    }
}
