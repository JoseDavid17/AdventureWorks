using MediatR;

namespace AdventureWorks.Application.Production.Queries.GetProductInventory;

public sealed record ProductInventoryItemDto(short LocationId,string LocationName,string Shelf, byte Bin,short Quantity);
public sealed record GetProductInventoryQuery(int ProductId): IRequest<IReadOnlyList<ProductInventoryItemDto>?>;

public sealed class GetProductInventoryQueryHandler(IProductionReader productReader) : IRequestHandler<GetProductInventoryQuery, IReadOnlyList<ProductInventoryItemDto>?>
{
    public async Task<IReadOnlyList<ProductInventoryItemDto>?> Handle(GetProductInventoryQuery request, CancellationToken cancellationToken)
    {
        return await productReader.GetInventoryByProductIdAsync(request.ProductId, cancellationToken);
    }
}
