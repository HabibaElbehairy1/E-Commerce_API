using AutoMapper;
using E_Commerce.Application.DTOs.Brands;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.DTOs.Types;
using E_Commerce.Application.DTOs.Users;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            //product
            CreateMap<Product, GetAllProductsResponse>()
                .ForCtorParam(
                    "ProductType",
                    opt => opt.MapFrom(src => src.ProductType.Name))
                .ForCtorParam(
                    "ProductBrand",
                    opt => opt.MapFrom(src => src.ProductBrand.Name));


            CreateMap<Product, GetProductByIdResponse>()
               .ForCtorParam(
                    "ProductType",
                    opt => opt.MapFrom(src => src.ProductType.Name))
                .ForCtorParam(
                    "ProductBrand",
                    opt => opt.MapFrom(src => src.ProductBrand.Name));

            CreateMap<ProductBrand, GetAllBrandsResponse>();
            CreateMap<ProductType, GetAllTypesResponse>();

            //order
            CreateMap<OrderAddress, AddressDto>();

            CreateMap<OrderItem, OrderItemDto>()
                .ForCtorParam("ProductId", opt => opt.MapFrom(src => src.Product.ProductId))
                .ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName))
                .ForCtorParam("PictureUrl", opt => opt.MapFrom(src => src.Product.PictureUrl))
                .ForCtorParam("Price", opt => opt.MapFrom(src => src.Price))
                .ForCtorParam("Quantity", opt => opt.MapFrom(src => src.Quantity));

            CreateMap<DeliveryMethod, DeliveryMethodDto>();

            CreateMap<Order, OrderResponse>()
                .ForCtorParam("Id", opt => opt.MapFrom(src => src.Id))
                .ForCtorParam("UserEmail", opt => opt.MapFrom(src => src.UserEmail))
                .ForCtorParam("OrderDate", opt => opt.MapFrom(src => src.OrderDate))
                .ForCtorParam("Status", opt => opt.MapFrom(src => src.Status))
                .ForCtorParam("ShippingAddress", opt => opt.MapFrom(src => src.ShippingAddress))
                .ForCtorParam("DeliveryMethod", opt => opt.MapFrom(src => src.DeliveryMethod.ShortName))
                .ForCtorParam("SubTotal", opt => opt.MapFrom(src => src.SubTotal))
                .ForCtorParam("Total", opt => opt.MapFrom(src => src.GetTotal()))
                .ForCtorParam("Items", opt => opt.MapFrom(src => src.Items));
        }
    }
}
