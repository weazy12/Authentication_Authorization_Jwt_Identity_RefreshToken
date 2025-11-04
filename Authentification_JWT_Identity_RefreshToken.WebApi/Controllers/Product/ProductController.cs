using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Product;
using Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Product.Create;
using Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Product.GetAll;
using Authentification_JWT_Identity_RefreshToken.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentification_JWT_Identity_RefreshToken.WebApi.Controllers.Product
{
    public class ProductController : BaseController
    {
        [HttpGet]
        [Authorize(Policy = "UserOrAdmin")]
        public async Task<IActionResult> GetAllProducts()
        {
            var result = await Mediator.Send(new GetAllProductsQuery());

            return HandleResult(result);
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
        {
            var result = await Mediator.Send(new CreateProductCommand(createProductDto));

            return HandleResult(result);
        }
    }
}
