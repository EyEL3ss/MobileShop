using System;
using System.Collections.Generic;
using System.Text;
using TestAppDiplom.Classes;

namespace TestAppDiplom.InterfaceServices
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllCategoriesAsync();
        Task<Category> GetCategoryByIdAsync(int id);
        Task<List<Category>> GetMainCategoriesAsync();
        Task<List<Category>> GetSubcategoriesAsync(int parentId);
    }
}
