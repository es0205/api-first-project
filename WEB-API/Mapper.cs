using AutoMapper;
using Entities;
namespace WEB_API
{
    public class Mapper : Profile
    {
        public Mapper()
        {
            CreateMap<Entities.Product, Entities.DTOs.ProductsDto>().ReverseMap();
            CreateMap<Entities.Order, Entities.DTOs.OrdersDto>().ReverseMap();
            CreateMap<Entities.User, Entities.DTOs.UserDto>().ReverseMap();
            CreateMap<Entities.Category, Entities.DTOs.CategoriesDto>().ReverseMap();
            CreateMap<Entities.OrderItem, Entities.DTOs.OrderItemsDto>().ReverseMap();

        }
    }
}
