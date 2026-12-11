using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Production.Queries.GetProductDescription;

public sealed record ProductDescriptionDto(int ProductDescriptionId, string Description, Guid rowguid, string ModifiedTime);

public sealed record GetProductDescriptionQuery(int? LastSeenId = null, int PageSize = 20) : IRequest<PagedResponse<ProductDescriptionDto>>;

public sealed class GetProductDescriptionQueryHandler(IProductionReader productDescription) : IRequestHandler<GetProductDescriptionQuery, PagedResponse<ProductDescriptionDto>>
{
    public async Task<PagedResponse<ProductDescriptionDto>> Handle(GetProductDescriptionQuery request, CancellationToken cancellationToken)
    {
        return await productDescription.GetProductDescriptionAsync(request.LastSeenId, request.PageSize, cancellationToken);
    }
}
