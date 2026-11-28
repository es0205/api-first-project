using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using Microsoft.EntityFrameworkCore;
namespace Services
{
    public class CategoriesService : ICategoriesService
    {
        private readonly ICategoriesRepository _categoriesRepository;

        public CategoriesService(ICategoriesRepository categoriesRepository)
        {
            _categoriesRepository = categoriesRepository;
        }

        public async Task AddCategory(Category category)
        {
            await _categoriesRepository.AddCategory(category);
        }

        public async Task<IEnumerable<Category>> GetAllCategories()
        {
            return await _categoriesRepository.GetAllCategories();
        }

        public async Task<Category> GetCategory(int id)
        {
            return await _categoriesRepository.GetCategory(id);
        }

        public async Task UpdateCategory(int id, Category updateCategoryDetails)
        {
            await _categoriesRepository.UpdateCategory(id, updateCategoryDetails);
        }
    }
}