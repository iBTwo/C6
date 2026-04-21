using Bai3.Models;

namespace Bai3.Services;

public class OrderService : IOrderService
{
    private readonly List<Order> _orders;
    private readonly IProductService _productService;

    public OrderService(IProductService productService)
    {
        _productService = productService;

        // Khởi tạo data mẫu cho orders
        _orders = new List<Order>
        {
            new Order
            {
                Id = 1,
                CustomerName = "Nguyen Van A",
                Products = new List<Product>
                {
                    productService.GetProductById(1)!,
                    productService.GetProductById(2)!
                }
            },
            new Order
            {
                Id = 2,
                CustomerName = "Tran Thi B",
                Products = new List<Product>
                {
                    productService.GetProductById(3)!,
                    productService.GetProductById(4)!,
                    productService.GetProductById(5)!
                }
            },
            new Order
            {
                Id = 3,
                CustomerName = "Le Van C",
                Products = new List<Product>
                {
                    productService.GetProductById(1)!
                }
            }
        };
    }

    public List<Order> GetAllOrders() => _orders;

    public Order? GetOrderById(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public Order CreateOrder(string customerName, List<int> productIds)
    {
        var products = new List<Product>();
        foreach (var productId in productIds)
        {
            var product = _productService.GetProductById(productId);
            if (product != null)
            {
                products.Add(product);
            }
        }

        var order = new Order
        {
            Id = _orders.Any() ? _orders.Max(o => o.Id) + 1 : 1,
            CustomerName = customerName,
            Products = products
        };

        _orders.Add(order);
        return order;
    }

    public bool UpdateOrder(int id, string customerName, List<int> productIds)
    {
        var existingOrder = GetOrderById(id);
        if (existingOrder == null)
            return false;

        var products = new List<Product>();
        foreach (var productId in productIds)
        {
            var product = _productService.GetProductById(productId);
            if (product != null)
            {
                products.Add(product);
            }
        }

        existingOrder.CustomerName = customerName;
        existingOrder.Products = products;
        return true;
    }

    public bool DeleteOrder(int id)
    {
        var order = GetOrderById(id);
        if (order == null)
            return false;

        _orders.Remove(order);
        return true;
    }
}
