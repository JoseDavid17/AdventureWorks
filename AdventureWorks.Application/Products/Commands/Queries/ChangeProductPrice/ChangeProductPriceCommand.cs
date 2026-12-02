using AdventureWorks.Domain;
using MediatR;

namespace AdventureWorks.Application.Products.Commands.Queries.ChangeProductPrice;

public sealed record ChangeProductPriceCommand(int ProductId, decimal NewPrice) : IRequest<ChangeProductPriceResult>;

public enum ChangeProductPriceResult
{
    Success,
    InvalidPrice,
    NotFound
}

public sealed class ChangeProductPriceHandler(IProductWriter productWriter) : IRequestHandler<ChangeProductPriceCommand, ChangeProductPriceResult>
{
    public async Task<ChangeProductPriceResult> Handle(ChangeProductPriceCommand request, CancellationToken cancellationToken)
    {
        decimal price = request.NewPrice;

        if (!ProductPriceRules.IsValidListPrice(request.NewPrice))
        {
            return ChangeProductPriceResult.InvalidPrice;
        }

        bool succeeded = await productWriter.SetPriceAsync(request.ProductId, price, cancellationToken);

        return succeeded ? ChangeProductPriceResult.Success : ChangeProductPriceResult.NotFound;
    }
}

