using System;
using System.Collections.Generic;
using System.Text;
using TestAppDiplom.Classes;

namespace TestAppDiplom.InterfaceServices
{
    public interface IWishlistService
    {
        Task<List<Product>> GetWishlistAsync(int userId);
        Task<bool> AddToWishlistAsync(int userId, int productId);
        Task<bool> RemoveFromWishlistAsync(int userId, int productId);
        Task<bool> IsInWishlistAsync(int userId, int productId);
        Task<int> GetWishlistCountAsync(int userId);
    }
}
