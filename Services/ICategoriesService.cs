using Entities;

namespace Services
{
    public interface ICategoriesService
    {
        Task AddCategory(Entities.DTOs.CategoriesDto category);
        Task<IEnumerable<Entities.DTOs.CategoriesDto>> GetAllCategories();
        Task<Entities.DTOs.CategoriesDto> GetCategory(int id);
        Task UpdateCategory(int id, Entities.DTOs.CategoriesDto updateCategoryDetails);
    }
}