using AdventureWorks.Application.Products;
using AdventureWorks.Application.Products.Queries.GetProductById;
using AdventureWorks.Application.Products.Queries.GetProducts;
using AdventureWorks.Application.Products.Queries.GetProductsWithCategory;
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

    public async Task<IReadOnlyList<ProductListItemDto>> ListAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Products
            .OrderBy(product => product.ProductId)
            .Select(product => new ProductListItemDto(
            product.ProductId,
            product.Name,
            product.ProductNumber,
            product.ListPrice,
            product.Color,
            product.Size))
        .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ProductsWithCategoryDTO>> ListWithCategoryAsync(CancellationToken cancellationToken)
    {
        var query =
        from product in dbContext.Products
        join subcategory in dbContext.ProductSubcategories
            on product.ProductSubcategoryId equals (int?)subcategory.ProductSubcategoryId
        join category in dbContext.ProductCategories
            on subcategory.ProductCategoryId equals category.ProductCategoryId
        orderby product.ProductId
        select new ProductsWithCategoryDTO(
           product.ProductId,
           product.Name,
           category.Name,
           subcategory.Name);

        return await query.ToListAsync(cancellationToken);
    }
}