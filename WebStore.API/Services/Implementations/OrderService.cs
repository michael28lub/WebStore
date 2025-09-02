using WebStore.API.Interfaces;
using WebStore.API.Models;
using WebStore.API.Services.Interfaces;

namespace WebStore.API.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    public OrderService(IOrderRepository orderRepository, IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        return await _orderRepository.GetAllAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        return await _orderRepository.GetOrderWithDetailsAsync(id);
    }

    public async Task<IEnumerable<Order>> GetUserOrdersAsync(int userId)
    {
        return await _orderRepository.GetUserOrdersAsync(userId);
    }

    public async Task<Order> CreateOrderAsync(Order order)
    {
        // Calculate total amount
        decimal total = 0;
        foreach (var item in order.OrderItems)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product == null)
                throw new InvalidOperationException($"Product with ID {item.ProductId} not found");

            if (product.StockQuantity < item.Quantity)
                throw new InvalidOperationException($"Insufficient stock for product {product.Name}");

            item.UnitPrice = product.Price;
            total += item.UnitPrice * item.Quantity;

            // Update stock
            product.StockQuantity -= item.Quantity;
            await _productRepository.UpdateAsync(product);
        }

        order.TotalAmount = total;
        order.OrderDate = DateTime.UtcNow;
        order.Status = OrderStatus.Pending;

        return await _orderRepository.AddAsync(order);
    }

    public async Task UpdateOrderStatusAsync(int orderId, OrderStatus status)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null)
            throw new InvalidOperationException($"Order with ID {orderId} not found");

        order.Status = status;
        await _orderRepository.UpdateAsync(order);
    }

    public async Task<bool> CancelOrderAsync(int orderId)
    {
        var order = await _orderRepository.GetOrderWithDetailsAsync(orderId);
        if (order == null || order.Status != OrderStatus.Pending)
            return false;

        // Restore stock
        foreach (var item in order.OrderItems)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId);
            if (product != null)
            {
                product.StockQuantity += item.Quantity;
                await _productRepository.UpdateAsync(product);
            }
        }

        order.Status = OrderStatus.Cancelled;
        await _orderRepository.UpdateAsync(order);
        return true;
    }

    public async Task<decimal> CalculateOrderTotalAsync(int orderId)
    {
        var order = await _orderRepository.GetOrderWithDetailsAsync(orderId);
        if (order == null)
            throw new InvalidOperationException($"Order with ID {orderId} not found");

        return order.OrderItems.Sum(item => item.UnitPrice * item.Quantity);
    }

    public async Task<IEnumerable<Order>> GetOrdersByStatusAsync(OrderStatus status)
    {
        return await _orderRepository.GetOrdersByStatusAsync(status);
    }
}
