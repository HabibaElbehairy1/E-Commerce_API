using AutoMapper;
using E_Commerce.Application.DTOs.Brands;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.DTOs.Types;
using E_Commerce.Domain.Entities;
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
            CreateMap<Product,GetAllProductsResponse>()
               .ForMember(
                dest => dest.ProductType,
                opt => opt.MapFrom(src => src.ProductType.Name))
               .ForMember(
                dest => dest.ProductBrand,
                opt => opt.MapFrom(src => src.ProductBrand.Name));


            CreateMap<Product, GetProductByIdResponse>()
               .ForMember(
                dest => dest.ProductType,
                opt => opt.MapFrom(src => src.ProductType.Name))
               .ForMember(
                dest => dest.ProductBrand,
                opt => opt.MapFrom(src => src.ProductBrand.Name));

            CreateMap<ProductBrand, GetAllBrandsResponse>();
            CreateMap<ProductType, GetAllTypesResponse>();
        }
    }
}
