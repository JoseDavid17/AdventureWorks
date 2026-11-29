using AdventureWorks.Application.Products;
using AdventureWorks.Application.Products.Queries.GetProductById;
using AdventureWorks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Infrastructure.Products;

public sealed class EfProductReader(AdventureWorksScaffoldedDbContext dbContext) : IProductReader
{
    public Task<ProductDto?> FindByIdAsync(int id, CancellationToken cancellationToken)
    {
        var query = dbContext.Products
            .Where(product => product.ProductId == id)
            .Select(product => new ProductDto(product.ProductId, product.Name));

        return query.FirstOrDefaultAsync(cancellationToken);
    }
}