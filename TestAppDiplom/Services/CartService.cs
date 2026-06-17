using System;
using System.Collections.Generic;
using System.Text;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;
using Microsoft.EntityFrameworkCore;

namespace TestAppDiplom.Services
{
    public class CartService : ICartService
    {
        private readonly IDbContextFactory<DbConnection> _contextFactory;

        public CartService(IDbContextFactory<DbConnection> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<CartItem>> GetCartAsync(int userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.CartItems
                .Include(c => c.Product)
                .Include(c => c.Variant)
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> GetCartCountAsync(int userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.CartItems
                .Where(c => c.UserId == userId)
                .SumAsync(c => c.Quantity);
        }

        public async Task<decimal> GetCartTotalAsync(int userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Product)
                .SumAsync(c => c.Product.Price * c.Quantity);
        }

        public async Task<bool> AddToCartAsync(int userId, int productId, int? variantId, int quantity)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var existingItem = await context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId &&
                                         c.ProductId == productId &&
                                         c.VariantId == variantId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                await context.CartItems.AddAsync(new CartItem
                {
                    UserId = userId,
                    ProductId = productId,
                    VariantId = variantId,
                    Quantity = quantity,
                    CreatedAt = DateTime.UtcNow
                });
            }

            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateQuantityAsync(int cartItemId, int quantity)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var cartItem = await context.CartItems.FindAsync(cartItemId);
            if (cartItem == null) return false;

            if (quantity <= 0)
            {
                context.CartItems.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = quantity;
                cartItem.UpdatedAt = DateTime.UtcNow;
            }

            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> RemoveFromCartAsync(int cartItemId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var cartItem = await context.CartItems.FindAsync(cartItemId);
            if (cartItem == null) return false;

            context.CartItems.Remove(cartItem);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ClearCartAsync(int userId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var cartItems = await context.CartItems
                .Where(c => c.UserId == userId)
                .ToListAsync();

            context.CartItems.RemoveRange(cartItems);
            return await context.SaveChangesAsync() > 0;
        }
    }
}
