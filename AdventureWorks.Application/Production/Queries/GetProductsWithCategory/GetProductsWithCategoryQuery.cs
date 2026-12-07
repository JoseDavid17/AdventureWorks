using MediatR;
namespace AdventureWorks.Application.Products.Queries.GetProductsWithCategory;

public sealed record GetProductsWithCategoryQuery : IRequest<IReadOnlyList<ProductsWithCategoryDTO>>;

public sealed class GetProductsWithCategoryHandler(IProductionReader productwithCategoryReader) : IRequestHandler<GetProductsWithCategoryQuery, IReadOnlyList< ProductsWithCategoryDTO>>
{
    public Task<IReadOnlyList<ProductsWithCategoryDTO>> Handle(GetProductsWithCategoryQuery request,CancellationToken cancellationToken)
    {
        return productwithCategoryReader.ListWithCategoryAsync(cancellationToken);
    }
}
