
using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Production.Queries.GetProducts
{
    public sealed record GetProductsQuery(int? LastSeenId = null, int PageSize = 20) : IRequest<PagedResponse<ProductListItemDto>>;


    public sealed class GetProductsQueryHandler(IProductionReader productionReader) : IRequestHandler<GetProductsQuery, PagedResponse<ProductListItemDto>>
    {
        public async Task<PagedResponse<ProductListItemDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            return await productionReader.GetProductsAsync(
                request.LastSeenId,
                request.PageSize,
                cancellationToken);
        }
    }
}
