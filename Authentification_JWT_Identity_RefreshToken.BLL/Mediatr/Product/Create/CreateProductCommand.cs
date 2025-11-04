using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Product;
using FluentResults;
using MediatR;

namespace Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Product.Create
{
    public record CreateProductCommand(CreateProductDto CreateProductDto) : IRequest<Result<ProductDto>>;
}
