using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Product;
using FluentResults;
using MediatR;

namespace Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Product.GetAll
{
    public record GetAllProductsQuery : IRequest<Result<IEnumerable<ProductDto>>>;
}
