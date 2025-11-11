using Ecommerce.Domain.Entities.ProductEntites;
using Ecommerce.Shared.DTOs.ProductDTOs;
using Mapster;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace Ecommerce.Services.MappingProfiles
{
    public class ProductToProductDTO
    {

        public static void ConfigureProductMapster(string? baseUrl)
        {
            TypeAdapterConfig<Product, ProductDTO>.NewConfig()
                .Map(dest => dest.ProductType, src => src.ProductType != null ? src.ProductType.Name : null)
                .Map(dest => dest.ProductBrand, src => src.ProductBrand != null ? src.ProductBrand.Name : null)
                .Map(dest => dest.PictureUrl, src => !string.IsNullOrEmpty(src.PictureUrl) ? $"{baseUrl}/{src.PictureUrl}" : null);
        }

    }
}