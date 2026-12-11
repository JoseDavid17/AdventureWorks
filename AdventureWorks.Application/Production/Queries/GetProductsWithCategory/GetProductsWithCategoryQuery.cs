using AdventureWorks.Application.Common.Models;
using MediatR;
namespace AdventureWorks.Application.Production.Queries.GetProductsWithCategory;

public sealed record GetProductsWithCategoryQuery(int? LastSeenId = null, int PageSize = 20) : IRequest<PagedResponse<ProductsWithCategoryDTO>>;

public sealed class GetProductsWithCategoryHandler(IProductionReader productwithCategoryReader) : IRequestHandler<GetProductsWithCategoryQuery, PagedResponse< ProductsWithCategoryDTO>>
{
    public async Task<PagedResponse<ProductsWithCategoryDTO>> Handle(GetProductsWithCategoryQuery request,CancellationToken cancellationToken)
    {
        return await productwithCategoryReader.ListWithCategoryAsync(request.LastSeenId, request.PageSize,cancellationToken);
    }
}
