using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class CategoriesRepository : ICategoriesRepository
    {
        private readonly ManagementDbContext _mdc;
        public CategoriesRepository(ManagementDbContext mdc)
        {
            _mdc = mdc;
        }
        public async Task AddCategory(Category category)
        {
            await _mdc.Categories.AddAsync(category);
            await _mdc.SaveChangesAsync();
        }

        public async Task<Category> GetCategory(int id)
        {

            var category = await _mdc.Categories.FirstOrDefaultAsync(c => c.Id == id);
            return category;
        }
        public async Task<IEnumerable<Category>> GetAllCategories()
        {
            return await _mdc.Categories.ToListAsync();
        }
        public async Task UpdateCategory(int id, Category updateCategoryDetails)
        {
            var category = await _mdc.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category != null)
            {
                category.CategoryName = updateCategoryDetails.CategoryName;
                await _mdc.SaveChangesAsync();
            }
        }
    }
}
