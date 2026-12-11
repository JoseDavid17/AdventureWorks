using AdventureWorks.Application.Common.Models;
using AdventureWorks.Application.Production.Queries.GetProductById;
using AdventureWorks.Application.Production.Queries.GetProductDescription;
using AdventureWorks.Application.Production.Queries.GetProductInventory;
using AdventureWorks.Application.Production.Queries.GetProductInventoryDetail;
using AdventureWorks.Application.Production.Queries.GetProductReview;
using AdventureWorks.Application.Production.Queries.GetProducts;
using AdventureWorks.Application.Production.Queries.GetProductsWithCategory;


namespace AdventureWorks.Application.Production
{
    public interface IProductionReader
    {
        Task<ProductDto?> FindByIdAsync(int id, CancellationToken cancellationToken);
        Task<PagedResponse<ProductListItemDto>> GetProductsAsync(int? lastSeenId, int pageSize, CancellationToken cancellationToken);
        Task<PagedResponse<ProductsWithCategoryDTO>> ListWithCategoryAsync(int? lastSeenId, int pageSize, CancellationToken cancellationToken);
        Task<IReadOnlyList<ProductInventoryItemDto>?> GetInventoryByProductIdAsync(int productId, CancellationToken cancellationToken);
        Task<PagedResponse<ProductDescriptionDto>> GetProductDescriptionAsync(int? lastSeenId, int pageSize, CancellationToken cancellationToken);
        Task<PagedResponse<ProductNameInventoryDTO>> GetProductInventory(int? lastSeenId, int pageSize, CancellationToken cancellationToken);
        Task<PagedResponse<ProductReviewDto>> GetProductReview(int? lastSeenId, int pageSize, CancellationToken cancellationToken);

    }
}
