using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Production.Queries.GetProductInventoryDetail;

public sealed record ProductNameInventoryDTO(string nameProduct, short quantity, string shelf, string nameLocation);

public sealed record GetProductNameInventoryQuery(int? LastSeenId = null, int PageSize = 20) : IRequest<PagedResponse<ProductNameInventoryDTO>>;

public sealed class GetProductInventoryDetailHandler(IProductionReader productionReader) : IRequestHandler<GetProductNameInventoryQuery, PagedResponse<ProductNameInventoryDTO>>
{
    public async Task<PagedResponse<ProductNameInventoryDTO>> Handle(GetProductNameInventoryQuery request, CancellationToken cancellationToken)
    {
        return await productionReader.GetProductInventory(request.LastSeenId, request.PageSize,cancellationToken);
    }

}
