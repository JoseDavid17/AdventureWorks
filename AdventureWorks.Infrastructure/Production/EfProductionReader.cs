using AdventureWorks.Application.Common.Models;
using AdventureWorks.Application.Production;
using AdventureWorks.Application.Production.Queries.GetProductById;
using AdventureWorks.Application.Production.Queries.GetProductDescription;
using AdventureWorks.Application.Production.Queries.GetProductInventory;
using AdventureWorks.Application.Production.Queries.GetProductInventoryDetail;
using AdventureWorks.Application.Production.Queries.GetProductReview;
using AdventureWorks.Application.Production.Queries.GetProducts;
using AdventureWorks.Application.Production.Queries.GetProductsWithCategory;
using AdventureWorks.Infrastructure.Common.Extensions;
using AdventureWorks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Infrastructure.Production;

public sealed class EfProductionReader(AdventureWorksScaffoldedDbContext _context) : IProductionReader
{
    public Task<ProductDto?> FindByIdAsync(int id, CancellationToken cancellationToken)
    {
        var query = _context.Products
            .Where(product => product.ProductId == id)
            .Select(product => new ProductDto(product.ProductId, product.Name));

        return query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedResponse<ProductListItemDto>> GetProductsAsync(int? lastSeenId, int pageSize, CancellationToken cancellationToken)
    {
        int actualPageSize = Math.Min(pageSize, 100);
        var query = _context.Products.AsNoTracking();

        if (lastSeenId.HasValue)
        {
            query = query.Where(p => p.ProductId > lastSeenId.Value);
        }

        return await query
            .AsNoTracking()
            .OrderBy(p => p.ProductId)
            .Select(p => new KeysetItem<ProductListItemDto>(p.ProductId,
                new ProductListItemDto(
                    p.ProductId,
                    p.Name,
                    p.ProductNumber,
                    p.ListPrice,
                    p.Color,
                    p.Size
                )))
            .ToKeysetPageAsync(actualPageSize, cancellationToken);
    }

    public async Task<PagedResponse<ProductsWithCategoryDTO>> ListWithCategoryAsync(int? lastSeenId, int pageSize, CancellationToken cancellationToken)
    {
        int actualPageSize = Math.Min(pageSize, 100);
        var query = _context.Products.AsNoTracking();

        if (lastSeenId.HasValue)
        {
            query = query.Where(p => p.ProductId > lastSeenId.Value);
        }

        return await query
            .Where(p => p.ProductSubcategory != null && p.ProductSubcategory.ProductCategory != null)
            .OrderBy(p => p.ProductId)
            .Select(p => new KeysetItem<ProductsWithCategoryDTO>(p.ProductId,
                new ProductsWithCategoryDTO(
                    p.ProductId,
                    p.Name,
                    p.ProductSubcategory!.ProductCategory.Name,
                    p.ProductSubcategory.Name)))
            .ToKeysetPageAsync(actualPageSize, cancellationToken);
    }

    public async Task<IReadOnlyList<ProductInventoryItemDto>?> GetInventoryByProductIdAsync(int productId, CancellationToken cancellationToken)
    {
        var productExists = await _context.Products.AnyAsync(p => p.ProductId == productId,cancellationToken);

        if (!productExists)
        {
            return null;
        }


        return await _context.ProductInventories
            .AsNoTracking()
            .Where(pi=>pi.ProductId==productId)
            .Select(pi=>new ProductInventoryItemDto(
            pi.LocationId,
            pi.Location.Name,
            pi.Shelf,
            pi.Bin,
            pi.Quantity
            )).ToListAsync(cancellationToken);
    }

    public async Task<PagedResponse<ProductNameInventoryDTO>> GetProductInventory(int? lastSeenId, int pageSize, CancellationToken cancellationToken)
    {
        int actualPageSize = Math.Min(pageSize, 100);
        var query = _context.Products.AsNoTracking();

        if (lastSeenId.HasValue)
        {
            query = query.Where(p => p.ProductId > lastSeenId.Value);
        }

        return await _context.ProductInventories
            .AsNoTracking()
            .OrderBy(inventory => inventory.ProductId)
            .ThenBy(inventory => inventory.LocationId)
            .Select(inventory => new KeysetItem<ProductNameInventoryDTO>(inventory.ProductId,
                new ProductNameInventoryDTO(
                    inventory.Product.Name,
                    inventory.Quantity,
                    inventory.Shelf,
                    inventory.Location.Name)))
            .ToKeysetPageAsync(actualPageSize, cancellationToken);

    }

    public async Task<PagedResponse<ProductDescriptionDto>> GetProductDescriptionAsync(int? lastSeenId, int pageSize, CancellationToken cancellationToken)
    {
        int actualPageSize = Math.Min(pageSize, 100);
        var query = _context.Products.AsNoTracking();

        if (lastSeenId.HasValue)
        {
            query = query.Where(p => p.ProductId > lastSeenId.Value);
        }

        return await _context.ProductDescriptions
            .AsNoTracking()
            .OrderBy(product => product.ProductDescriptionId)
            .Select(product => new KeysetItem<ProductDescriptionDto>(product.ProductDescriptionId,
                new ProductDescriptionDto(
                    product.ProductDescriptionId,
                    product.Description,
                    product.Rowguid,
                    product.ModifiedDate.ToString("yyyy-MM-dd HH:mm:ss.fff"))))
            .ToKeysetPageAsync(actualPageSize, cancellationToken);
    }

    public async Task<PagedResponse<ProductNameInventoryDTO>> GetNameInventoryAsync(int? lastSeenId, int pageSize, CancellationToken cancellationToken)
    {
        int actualPageSize = Math.Min(pageSize, 100);
        var query = _context.Products.AsNoTracking();

        if (lastSeenId.HasValue)
        {
            query = query.Where(p => p.ProductId > lastSeenId.Value);
        }
        return await _context.ProductInventories
            .AsNoTracking()
            .OrderBy(inv => inv.ProductId)
            .Select(inv => new KeysetItem<ProductNameInventoryDTO>(inv.ProductId,
                new ProductNameInventoryDTO(
                    inv.Product.Name,
                    inv.Quantity,
                    inv.Shelf,
                    inv.Location.Name)))
            .ToKeysetPageAsync(actualPageSize, cancellationToken);
    }

    public async Task<PagedResponse<ProductReviewDto>> GetProductReview(int? lastSeenId, int pageSize, CancellationToken cancellationToken)
    {
        int actualPageSize = Math.Min(pageSize, 100);
        var query = _context.Products.AsNoTracking();

        if (lastSeenId.HasValue)
        {
            query = query.Where(p => p.ProductId > lastSeenId.Value);
        }

        return await _context.ProductReviews
           .AsNoTracking()
           .OrderBy(PR => PR.ProductId)
           .Select(PR => new KeysetItem<ProductReviewDto>(PR.ProductId,
               new ProductReviewDto(
                   PR.Product.Name,
                   PR.ReviewerName,
                   PR.ReviewDate.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                   PR.EmailAddress,
                   PR.Rating,
                   PR.Comments!,
                   PR.ModifiedDate.ToString("yyyy-MM-dd HH:mm:ss.fff")

                   )))
           .ToKeysetPageAsync(actualPageSize, cancellationToken);
    }
}
