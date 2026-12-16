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
        }
    }
}
