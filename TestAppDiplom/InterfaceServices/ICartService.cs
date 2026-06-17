using System;
using System.Collections.Generic;
using System.Text;
using TestAppDiplom.Classes;

namespace TestAppDiplom.InterfaceServices
{
    public interface ICartService
    {
        Task<List<CartItem>> GetCartAsync(int userId);
        Task<int> GetCartCountAsync(int userId);
        Task<decimal> GetCartTotalAsync(int userId);
        Task<bool> AddToCartAsync(int userId, int productId, int? variantId, int quantity);
        Task<bool> UpdateQuantityAsync(int cartItemId, int quantity);
        Task<bool> RemoveFromCartAsync(int cartItemId);
        Task<bool> ClearCartAsync(int userId);
    }
}
