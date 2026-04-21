using Bai3.Models;

namespace Bai3.Services;

public interface IOrderService
{
    List<Order> GetAllOrders();
    Order? GetOrderById(int id);
    Order CreateOrder(string customerName, List<int> productIds);
    bool UpdateOrder(int id, string customerName, List<int> productIds);
    bool DeleteOrder(int id);
}
