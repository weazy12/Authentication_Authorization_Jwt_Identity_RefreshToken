using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Product;
using AutoMapper;

namespace Authentification_JWT_Identity_RefreshToken.BLL.Mapping.Product
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<DAL.Entities.Product, ProductDto>();
            CreateMap<CreateProductDto, DAL.Entities.Product>();
        }
    }
}
