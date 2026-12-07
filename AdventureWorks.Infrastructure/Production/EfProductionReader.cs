using AdventureWorks.Application.Products;
using AdventureWorks.Application.Products.Queries.GetProductById;
using AdventureWorks.Application.Products.Queries.GetProductDescription;
using AdventureWorks.Application.Products.Queries.GetProductInventory;
using AdventureWorks.Application.Products.Queries.GetProducts;
using AdventureWorks.Application.Products.Queries.GetProductsWithCategory;
using AdventureWorks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Infrastructure.Products;

public sealed class EfProductionReader(AdventureWorksScaffoldedDbContext _context) : IProductionReader
{
    public Task<ProductDto?> FindByIdAsync(int id, CancellationToken cancellationToken)
    {
        var query = _context.Products
            .Where(product => product.ProductId == id)
            .Select(product => new ProductDto(product.ProductId, product.Name));

        return query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ProductListItemDto>> ListAsync(CancellationToken cancellationToken)
    {
        return await _context.Products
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
        return await _context.Products
            .Where(p => p.ProductSubcategory != null && p.ProductSubcategory.ProductCategory != null)
            .Select(p => new ProductsWithCategoryDTO(
                p.ProductId,
                p.Name,
                p.ProductSubcategory!.ProductCategory.Name, 
                p.ProductSubcategory.Name               
            ))
            .ToListAsync(cancellationToken);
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

    public async Task<IReadOnlyList<ProductDescriptionDto>> GetProductDescriptionAsync(CancellationToken cancellationToken)
    {
        return await _context.ProductDescriptions
            .OrderBy(product => product.ProductDescriptionId)
            .Select(product => new ProductDescriptionDto(
                product.ProductDescriptionId,
                product.Description,
                product.Rowguid,
                product.ModifiedDate.ToString("yyyy-MM-dd HH:mm:ss.fff")
                )).ToListAsync(cancellationToken);
    }
}