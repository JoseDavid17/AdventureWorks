using MediatR;

namespace AdventureWorks.Application.Production.Queries.GetProductById;

public sealed record ProductDto(int Id, string Name);

public sealed record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;

public sealed class GetProductByIdHandler(IProductionReader productReader) : IRequestHandler<GetProductByIdQuery,ProductDto?>
{
    public Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        return productReader.FindByIdAsync(request.Id, cancellationToken);
    }
}
