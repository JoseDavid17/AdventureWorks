using AdventureWorks.Api.Contracts.Products;
using AdventureWorks.Application.Products.Commands.Queries.ChangeProductPrice;
using AdventureWorks.Application.Products.Queries.GetProductById;
using AdventureWorks.Application.Products.Queries.GetProducts;
using AdventureWorks.Application.Products.Queries.GetProductsWithCategory;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AdventureWorks.Api.Controllers
{

    [ApiController]
    [Route("api/products")]
    public sealed class ProductsController(ISender sender) : ControllerBase
    {
        [HttpGet("{id:int}")]

        public async Task<ActionResult<ProductDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var query = new GetProductByIdQuery(id);

            var product = await sender.Send(query, cancellationToken);

            if(product is null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetProducts(CancellationToken cancellationToken)
        {
            var products = await sender.Send(new GetProductsQuery(), cancellationToken);
            return Ok(products);
        }

        [HttpGet("with-category")]

        public async Task<ActionResult<IReadOnlyList<ProductsWithCategoryDTO>>> GetProductsWithCategory(CancellationToken cancellation)
        {
            var productsWithCategory = await sender.Send(new GetProductsWithCategoryQuery(), cancellation);

            return Ok(productsWithCategory);
        }

        [HttpPut("{id:int}/price")]
        public async Task<IActionResult> ChangePrice(int id,[FromBody] ChangeProductPriceRequest request, CancellationToken cancellationToken)
        {
            if (request.NewPrice is not decimal newPrice)
            {
                return BadRequest("Envía el campo newPrice.");
            }

            var result = await sender.Send(
                new ChangeProductPriceCommand(id, newPrice),
                cancellationToken);

            return result switch
            {
                ChangeProductPriceResult.Success => NoContent(),
                ChangeProductPriceResult.NotFound => NotFound(),
                _ => BadRequest("El precio debe estar entre 0 y 922337203685477.5807, con hasta cuatro decimales.")
            };
        }
    }
}
