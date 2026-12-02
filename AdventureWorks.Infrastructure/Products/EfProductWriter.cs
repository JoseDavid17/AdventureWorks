using AdventureWorks.Application.Products;
using AdventureWorks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Infrastructure.Products;

public sealed class EfProductWriter(AdventureWorksScaffoldedDbContext dbContext) : IProductWriter
{
    public async Task<bool> SetPriceAsync(int productId, decimal newPrice, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products
            .AsTracking()
            .SingleOrDefaultAsync(p => p.ProductId == productId, cancellationToken);

        if (product is null)
        {
            return false;
        }

        if (product.ListPrice == newPrice)
        {
            return true;
        }

        product.ListPrice = newPrice;
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}