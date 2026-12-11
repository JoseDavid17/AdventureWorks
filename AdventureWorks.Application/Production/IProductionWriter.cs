namespace AdventureWorks.Application.Production;

public interface IProductionWriter
{
    Task<bool> SetPriceAsync(int productId, decimal newPrice, CancellationToken cancellationToken);

    Task<AdjustInventoryWriteResult> AdjustInventoryAsync( int productId, short locationId, int quantityAdjustment, CancellationToken cancellationToken);
}
public enum AdjustInventoryWriteResult
{
    Success,
    ProductOrLocationNotFound,
    InsufficientStock
}