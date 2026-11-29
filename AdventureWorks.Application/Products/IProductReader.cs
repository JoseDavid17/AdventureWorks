using AdventureWorks.Application.Products.Queries.GetProductById;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventureWorks.Application.Products
{
    public interface IProductReader
    {
        Task<ProductDto?> FindByIdAsync(int id, CancellationToken cancellationToken);

    }
}
