using Entities;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public Task AddProduct(Product product)
        {
            return _productRepository.AddProduct(product);
        }

        public Task<Product> GetProduct(int id)
        {
            return _productRepository.GetProduct(id);
        }

        public Task<List<Product>> GetAllProducts(int position, int skip, string? desc, int?[] categoryIds, int minPrice, int maxPrice)
        {
            return _productRepository.GetAllProducts(position, skip, desc, categoryIds,minPrice,maxPrice);
        }

        public Task UpdateProduct(int id, Product updateProductDetails)
        {
            return _productRepository.UpdateProduct(id, updateProductDetails);
        }
    }
}
