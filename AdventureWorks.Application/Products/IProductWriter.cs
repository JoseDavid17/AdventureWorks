namespace AdventureWorks.Application.Products;

public interface IProductWriter
{
    Task<bool> SetPriceAsync(int productId, decimal newPrice, CancellationToken cancellationToken);
}
