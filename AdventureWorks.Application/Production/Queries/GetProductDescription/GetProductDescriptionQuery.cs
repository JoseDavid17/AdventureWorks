using MediatR;

namespace AdventureWorks.Application.Products.Queries.GetProductDescription;

public sealed record ProductDescriptionDto(int ProductDescriptionId, string Description, Guid rowguid, string ModifiedTime);

public sealed record GetProductDescriptionQuery() : IRequest<IReadOnlyList<ProductDescriptionDto>>;

public sealed class GetProductDescriptionQueryHandler(IProductionReader productDescription) : IRequestHandler<GetProductDescriptionQuery, IReadOnlyList<ProductDescriptionDto>>
{
    public Task<IReadOnlyList<ProductDescriptionDto>> Handle(GetProductDescriptionQuery request, CancellationToken cancellationToken)
    {
        return productDescription.GetProductDescriptionAsync(cancellationToken);
    }
}
