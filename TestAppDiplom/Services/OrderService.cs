using System;
using System.Collections.Generic;
using System.Text;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;
using Microsoft.EntityFrameworkCore;

namespace TestAppDiplom.Services
{
    public class OrderService : IOrderService
    {
        private readonly IDbContextFactory<DbConnection> _contextFactory;
        private readonly ICartService _cartService;

        public OrderService(IDbContextFactory<DbConnection> contextFactory, ICartService cartService)
        {
            _contextFactory = contextFactory;
            _cartService = cartService;
        }

        public async Task<Order> GetOrderByIdAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Order>> GetUserOrdersAsync(int userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order> CreateOrderAsync(int userId, string deliveryMethod, string deliveryAddress,
            DateTime? deliveryDate, string deliveryTimeSlot, string paymentMethod, string couponCode = null)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            await using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var cartItems = await _cartService.GetCartAsync(userId);
                if (!cartItems.Any())
                    throw new Exception("Корзина пуста");

                var subtotal = await _cartService.GetCartTotalAsync(userId);
                var deliveryCost = deliveryMethod == "courier" ? 500 : 0;
                var total = subtotal + deliveryCost;

                var order = new Order
                {
                    OrderNumber = GenerateOrderNumber(),
                    UserId = userId,
                    TotalAmount = total,
                    DeliveryMethod = deliveryMethod,
                    DeliveryAddress = deliveryAddress,
                    DeliveryDate = deliveryDate,
                    DeliveryTimeSlot = deliveryTimeSlot,
                    PaymentMethod = paymentMethod,
                    PaymentStatus = "pending",
                    Status = "new",
                    CreatedAt = DateTime.UtcNow
                };

                await context.Orders.AddAsync(order);
                await context.SaveChangesAsync();

                foreach (var item in cartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        VariantId = item.VariantId,
                        ProductName = item.Product?.Name ?? "Товар",
                        ProductPrice = item.Product?.Price ?? 0,
                        Quantity = item.Quantity,
                        TotalPrice = (item.Product?.Price ?? 0) * item.Quantity
                    };

                    await context.OrderItems.AddAsync(orderItem);
                }

                await context.SaveChangesAsync();
                await _cartService.ClearCartAsync(userId);

                await transaction.CommitAsync();
                return order;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var order = await context.Orders.FindAsync(orderId);
            if (order == null) return false;

            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;

            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> CancelOrderAsync(int orderId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var order = await context.Orders.FindAsync(orderId);
            if (order == null) return false;

            if (order.Status != "new" && order.Status != "confirmed")
                return false;

            order.Status = "cancelled";
            order.UpdatedAt = DateTime.UtcNow;

            return await context.SaveChangesAsync() > 0;
        }

        private string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.Now:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}";
        }
    }
}
