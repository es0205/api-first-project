using Entities;

namespace Services
{
    public interface ICategoriesService
    {
        Task AddCategory(Category category);
        Task<IEnumerable<Category>> GetAllCategories();
        Task<Category> GetCategory(int id);
        Task UpdateCategory(int id, Category updateCategoryDetails);
    }
}