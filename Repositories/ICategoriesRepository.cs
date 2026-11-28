using Entities;

namespace Repositories
{
    public interface ICategoriesRepository
    {
        Task AddCategory(Category category);
        Task<IEnumerable<Category>> GetAllCategories();
        Task<Category> GetCategory(int id);
        Task UpdateCategory(int id, Category updateCategoryDetails);
    }
}