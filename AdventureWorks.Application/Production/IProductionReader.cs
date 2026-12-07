using AdventureWorks.Application.Products.Queries.GetProductById;
using AdventureWorks.Application.Products.Queries.GetProductDescription;
using AdventureWorks.Application.Products.Queries.GetProductInventory;
using AdventureWorks.Application.Products.Queries.GetProducts;
using AdventureWorks.Application.Products.Queries.GetProductsWithCategory;


namespace AdventureWorks.Application.Products
{
    public interface IProductionReader
    {
        Task<ProductDto?> FindByIdAsync(int id, CancellationToken cancellationToken);
        Task<IReadOnlyList<ProductListItemDto>> ListAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<ProductsWithCategoryDTO>> ListWithCategoryAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<ProductInventoryItemDto>?> GetInventoryByProductIdAsync(int productId, CancellationToken cancellationToken);
        Task<IReadOnlyList<ProductDescriptionDto>> GetProductDescriptionAsync(CancellationToken cancellationToken);
    }
}
