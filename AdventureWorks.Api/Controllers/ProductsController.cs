using AdventureWorks.Application.Products.Queries.GetProductById;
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
    }
}
