using System;
using System.Collections.Generic;
using System.Text;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;
using Microsoft.EntityFrameworkCore;

namespace TestAppDiplom.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IDbContextFactory<DbConnection> _contextFactory;

        public CategoryService(IDbContextFactory<DbConnection> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var categories = await context.Categories
                .OrderBy(c => c.SortOrder ?? int.MaxValue)
                .ToListAsync();

            // ✅ Устанавливаем иконки ПОСЛЕ загрузки
            foreach (var category in categories)
            {
                category.Icon = CategoryIconHelper.GetIcon(category.Name);
            }

            return categories;
        }

        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var category = await context.Categories
                .Include(c => c.Subcategories)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category != null)
            {
                category.Icon = CategoryIconHelper.GetIcon(category.Name);
            }

            return category;
        }

        public async Task<List<Category>> GetMainCategoriesAsync()
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var categories = await context.Categories
                .Where(c => c.ParentId == null && c.IsActive == true)
                .OrderBy(c => c.SortOrder ?? int.MaxValue)
                .ToListAsync();

            // ✅ Устанавливаем иконки ПОСЛЕ загрузки
            foreach (var category in categories)
            {
                category.Icon = CategoryIconHelper.GetIcon(category.Name);
            }

            return categories;
        }

        public async Task<List<Category>> GetSubcategoriesAsync(int parentId)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            var categories = await context.Categories
                .Where(c => c.ParentId == parentId && c.IsActive == true)
                .OrderBy(c => c.SortOrder ?? int.MaxValue)
                .ToListAsync();

            foreach (var category in categories)
            {
                category.Icon = CategoryIconHelper.GetIcon(category.Name);
            }

            return categories;
        }
    }
}
