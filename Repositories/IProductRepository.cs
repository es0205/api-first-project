using Entities;
namespace Repositories
{
    public interface IProductRepository
    {
        Task AddProduct(Product product);
        Task<Product> GetProduct(int id);
        Task<List<Product>> GetAllProducts(int position, int skip, string? desc, int?[] categoryIds, int minPrice, int maxPrice);
        Task UpdateProduct(int id, Product updateProductDetails);
    }
}