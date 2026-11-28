using Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services
{
    public interface IProductService
    {
        Task AddProduct(Product product);
        Task<List<Product>> GetAllProducts(int position, int skip, string? desc, int?[] categoryIds, int minPrice, int maxPrice);
        Task<Product> GetProduct(int id);
        Task UpdateProduct(int id, Product updateProductDetails);
    }
}