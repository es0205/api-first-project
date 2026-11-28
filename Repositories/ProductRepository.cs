using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ManagementDbContext _mdc;
        private readonly List<Product> _products;   
        public ProductRepository(ManagementDbContext mdc)
        {
            _mdc = mdc;
            _products = new List<Product>();
        }
        public async Task AddProduct(Product product)
        {
            await _mdc.Products.AddAsync(product);
            await _mdc.SaveChangesAsync();
        }

        public async Task<Product> GetProduct(int id)
        {

            var product = await _mdc.Products.FirstOrDefaultAsync(p => p.Id == id);
            return product;
        }
        public async Task<List<Product>> GetAllProducts(int position, int skip, string? desc,
            int?[] categoryIds, int minPrice, int maxPrice)
        {

             var query = _mdc.Products.Where(product =>
             (desc == null ? true : product.Description.Contains(desc))
             && (minPrice == 0 ? true : product.Price >= minPrice)
             && (maxPrice == 0 ? true : product.Price <= maxPrice)
             && (categoryIds.Length == 0 ? true : categoryIds.Contains(product.CategoryId)))
             .OrderBy(product => product.Price);
            List<Product> products = await query.ToListAsync();
             return products;
        }
        public async Task UpdateProduct(int id, Product updateProductDetails)
        {
            var product = await _mdc.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product != null)
            {
                product.ProductName = updateProductDetails.ProductName;
                product.Description = updateProductDetails.Description;
                product.Price = updateProductDetails.Price;
                product.ImageName = updateProductDetails.ImageName;
                product.CategoryId = updateProductDetails.CategoryId;
                await _mdc.SaveChangesAsync();
            }
        }
    }
}
