using AdventureWorks.Application.Products;
using AdventureWorks.Application.Products.Queries.GetProductById;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventureWorks.Infrastructure.Products
{
    public sealed class InMemoryProductReader : IProductReader
    {
        public Task<ProductDto?> FindByIdAsync(int id, CancellationToken cancellationToken)
        {
            ProductDto? product = id switch
            {
                1 => new ProductDto(1, "Mountain Bike"),
                2 => new ProductDto(2, "Adjustable Race"),
                _ => null
            };

            return Task.FromResult(product);
        }
    }
}
