using AutoMapper;
using Entities;
using Entities.DTOs;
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

        private readonly IMapper _mapper;
        public CategoriesRepository(ManagementDbContext mdc, IMapper mapper)
        {
            _mdc = mdc;
            _mapper = mapper;
        }
        public async Task AddCategory(CategoriesDto category)
        {
            var categoryEntity = _mapper.Map< CategoriesDto, Category>(category);
            await _mdc.Categories.AddAsync(categoryEntity);
            await _mdc.SaveChangesAsync();
        }

        public async Task<Entities.DTOs.CategoriesDto> GetCategory(int id)
        {

            var category = await _mdc.Categories.FirstOrDefaultAsync(c => c.Id == id);
            var categoryDto = _mapper.Map<Category,Entities.DTOs.CategoriesDto>(category);
            return categoryDto;
        }
        public async Task<IEnumerable<Entities.DTOs.CategoriesDto>> GetAllCategories()
        {
            var categories = await _mdc.Categories.ToListAsync();
            var categoriesDto = _mapper.Map<IEnumerable<Category>, IEnumerable<Entities.DTOs.CategoriesDto>>(categories);
            return categoriesDto;
        }
        public async Task UpdateCategory(int id, CategoriesDto updateCategoryDetails)
        {
            var cat=_mapper.Map<CategoriesDto, Category>(updateCategoryDetails);
            var category = await _mdc.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category != null)
            {
                category.CategoryName = cat.CategoryName;
                await _mdc.SaveChangesAsync();
            }
        }
    }
}
