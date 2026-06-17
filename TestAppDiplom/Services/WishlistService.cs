using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;

namespace TestAppDiplom.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IDbContextFactory<DbConnection> _contextFactory;

        public WishlistService(IDbContextFactory<DbConnection> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Product>> GetWishlistAsync(int userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.WishlistItems
                .Where(w => w.UserId == userId)
                .Include(w => w.Product)
                .ThenInclude(p => p.Category)
                .Select(w => w.Product)
                .ToListAsync();
        }

        public async Task<bool> AddToWishlistAsync(int userId, int productId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var existing = await context.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);

            if (existing != null) return true;

            await context.WishlistItems.AddAsync(new WishlistItem
            {
                UserId = userId,
                ProductId = productId,
                CreatedAt = DateTime.UtcNow
            });

            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> RemoveFromWishlistAsync(int userId, int productId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var item = await context.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);

            if (item == null) return false;

            context.WishlistItems.Remove(item);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> IsInWishlistAsync(int userId, int productId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.WishlistItems
                .AnyAsync(w => w.UserId == userId && w.ProductId == productId);
        }

        public async Task<int> GetWishlistCountAsync(int userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.WishlistItems
                .CountAsync(w => w.UserId == userId);
        }
    }
}
