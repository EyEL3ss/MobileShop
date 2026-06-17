using System;
using System.Collections.Generic;
using System.Text;
using TestAppDiplom.Classes;

namespace TestAppDiplom.InterfaceServices
{
    public interface IOrderService
    {
        Task<Order> GetOrderByIdAsync(int id);
        Task<List<Order>> GetUserOrdersAsync(int userId);
        Task<Order> CreateOrderAsync(int userId, string deliveryMethod, string deliveryAddress,  DateTime? deliveryDate, string deliveryTimeSlot,  string paymentMethod, string couponCode = null);
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);
        Task<bool> CancelOrderAsync(int orderId);

    }
}
