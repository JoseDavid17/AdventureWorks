using AdventureWorks.Api.Contracts.Production;
using AdventureWorks.Api.Contracts.Products;
using AdventureWorks.Api.Filters;
using AdventureWorks.Application.Production.Commands.AdjustInventory;
using AdventureWorks.Application.Products.Commands.ChangeProductPrice;
using AdventureWorks.Application.Products.Queries.GetProductById;
using AdventureWorks.Application.Products.Queries.GetProductDescription;
using AdventureWorks.Application.Products.Queries.GetProductInventory;
using AdventureWorks.Application.Products.Queries.GetProducts;
using AdventureWorks.Application.Products.Queries.GetProductsWithCategory;
using AdventureWorks.Infrastructure.Persistence.Entities;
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

            var product = await sender.Send(new GetProductByIdQuery(id), cancellationToken);

            if (product is null)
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

        [HttpGet("{id:int}/inventory")]
        public async Task<ActionResult<IReadOnlyList<ProductInventoryItemDto>>> GetInventory(int id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetProductInventoryQuery(id), cancellationToken);

            if(result is null)
            {
                return NotFound(new { message = $"El producto {id} no existe"});
            }
            return Ok(result);
        }

        [HttpGet("product-description")]

        public async Task<ActionResult<IReadOnlyList<ProductDescriptionDto>>> GetDescription(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetProductDescriptionQuery(), cancellationToken);

            return Ok(result);
        }

        [HttpPost("{id:int}/inventory/adjust")]
        [Idempotent] 
        public async Task<IActionResult> AdjustInventory(int id, [FromBody] AdjustInventoryRequest request, CancellationToken cancellationToken)
        {
            var command = new AdjustInventoryCommand(id, request.LocationId, request.QuantityAdjustment);

            var result = await sender.Send(command, cancellationToken);

            return result switch
            {
                AdjustInventoryResult.Success => Ok(new { message = "Inventario ajustado correctamente." }),
                AdjustInventoryResult.NotFound => NotFound(new { message = "El producto o la ubicación no existen en el inventario." }),
                AdjustInventoryResult.InsufficientStock => BadRequest(new { message = "El ajuste dejaría el stock en valores negativos." }),
                _ => BadRequest()
            };
        }
    }
}
