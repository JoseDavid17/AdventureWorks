using AdventureWorks.Application.Products.Queries.GetProductById;
using AdventureWorks.Application.Products.Queries.GetProducts;
using AdventureWorks.Application.Products.Queries.GetProductsWithCategory;


namespace AdventureWorks.Application.Products
{
    public interface IProductReader
    {
        Task<ProductDto?> FindByIdAsync(int id, CancellationToken cancellationToken);
        Task<IReadOnlyList<ProductListItemDto>> ListAsync(CancellationToken cancellationToken);

        Task<IReadOnlyList<ProductsWithCategoryDTO>> ListWithCategoryAsync(CancellationToken cancellationToken);

    }
}
