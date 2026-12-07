
using MediatR;

namespace AdventureWorks.Application.Products.Queries.GetProducts
{
    public sealed record GetProductsQuery : IRequest<IReadOnlyList<ProductListItemDto>>;

    public sealed class GetProductsHandler(IProductionReader productReader) : IRequestHandler<GetProductsQuery, IReadOnlyList<ProductListItemDto>>
    {
        public Task<IReadOnlyList<ProductListItemDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            return productReader.ListAsync(cancellationToken);
        }
    }
}
