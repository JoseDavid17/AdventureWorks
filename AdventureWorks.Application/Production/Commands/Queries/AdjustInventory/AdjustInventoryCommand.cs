using AdventureWorks.Application.Products;
using MediatR;

namespace AdventureWorks.Application.Production.Commands.AdjustInventory;

public enum AdjustInventoryResult
{
    Success,
    NotFound,
    InsufficientStock
}

public sealed record AdjustInventoryCommand(int ProductId,short LocationId,int QuantityAdjustment) : IRequest<AdjustInventoryResult>;

public sealed class AdjustInventoryCommandHandler(IProductionWriter productionWriter) : IRequestHandler<AdjustInventoryCommand, AdjustInventoryResult>
{
    public async Task<AdjustInventoryResult> Handle(AdjustInventoryCommand request, CancellationToken cancellationToken)
    {
        var writeResult = await productionWriter.AdjustInventoryAsync(
            request.ProductId,
            request.LocationId,
            request.QuantityAdjustment,
            cancellationToken);

        return writeResult switch
        {
            AdjustInventoryWriteResult.Success => AdjustInventoryResult.Success,
            AdjustInventoryWriteResult.ProductOrLocationNotFound => AdjustInventoryResult.NotFound,
            AdjustInventoryWriteResult.InsufficientStock => AdjustInventoryResult.InsufficientStock,
            _ => AdjustInventoryResult.NotFound
        };
    }
}