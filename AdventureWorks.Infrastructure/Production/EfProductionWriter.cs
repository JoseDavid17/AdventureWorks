using AdventureWorks.Application.Production;
using AdventureWorks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Infrastructure.Production;

public sealed class EfProductionWriter(AdventureWorksScaffoldedDbContext context) : IProductionWriter
{
    public async  Task<AdjustInventoryWriteResult> AdjustInventoryAsync(int productId, short locationId, int quantityAdjustment, CancellationToken cancellationToken)
    {
        var inventory = await context.ProductInventories
            .FirstOrDefaultAsync(pi => pi.ProductId == productId && pi.LocationId == locationId, cancellationToken);

        if (inventory is null)
        {
            return AdjustInventoryWriteResult.ProductOrLocationNotFound;
        }

        int newQuantity = inventory.Quantity + quantityAdjustment;
        if (newQuantity < 0)
        {
            return AdjustInventoryWriteResult.InsufficientStock;
        }

        inventory.Quantity = (short)newQuantity;
        inventory.ModifiedDate = DateTime.Now;

        await context.SaveChangesAsync(cancellationToken);
        return AdjustInventoryWriteResult.Success;
    }

    public async Task<bool> SetPriceAsync(int productId, decimal newPrice, CancellationToken cancellationToken)
    {
        var product = await context.Products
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
        await context.SaveChangesAsync(cancellationToken);

        return true;
    }
}