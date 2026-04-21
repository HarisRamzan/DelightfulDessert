using AutoMapper;
using DelightfulDessert.Application.DTOs.Auth;
using DelightfulDessert.Application.DTOs.Category;
using DelightfulDessert.Application.DTOs.Order;
using DelightfulDessert.Application.DTOs.Product;
using DelightfulDessert.Application.DTOs.User;
using DelightfulDessert.Domain.Entities;

namespace DelightfulDessert.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<User, DTOs.User.UserDto>();
        CreateMap<RegisterDto, User>();

        // Category mappings
        CreateMap<Category, CategoryDto>();
        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();

        // SubCategory mappings
        CreateMap<SubCategory, SubCategoryDto>();
        CreateMap<CreateSubCategoryDto, SubCategory>();
        CreateMap<UpdateSubCategoryDto, SubCategory>();

        // Product mappings
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.SubCategoryName, opt => opt.MapFrom(src => src.SubCategory != null ? src.SubCategory.Name : null))
            .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.ProductImages.Select(pi => pi.ImageUrl).ToList()));
        
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();

        // ProductImage mappings
        CreateMap<ProductImage, ProductImageDto>();

        // Order mappings
        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.Name))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));
        
        CreateMap<CreateOrderDto, Order>();

        // OrderItem mappings
        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name));
        
        CreateMap<CreateOrderItemDto, OrderItem>();
    }
}
