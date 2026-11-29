using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using AdventureWorks.Application.Products;

namespace AdventureWorks.Application.Products.Queries.GetProductById;

public sealed record ProductDto(int Id, string Name);

public sealed record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;

public sealed class GetProductByIdHandler(IProductReader productReader) : IRequestHandler<GetProductByIdQuery,ProductDto?>
{
    public Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        return productReader.FindByIdAsync(request.Id, cancellationToken);
    }
}
