using AdventureWorks.Application.Common.Models;
using MediatR;

namespace AdventureWorks.Application.Production.Queries.GetProductReview;

public sealed record ProductReviewDto(string Name, string ReviewerName, string ReviewDate, string EmailAddress, int Rating, string Comments, string ModifiedTime);

public sealed record GetProductReviewQuery(int? LastSeenId = null, int PageSize = 20) : IRequest<PagedResponse<ProductReviewDto>>;

public sealed class GetProductReviewQueryHandler(IProductionReader productreview) : IRequestHandler<GetProductReviewQuery,PagedResponse<ProductReviewDto>>
{
    public async Task<PagedResponse<ProductReviewDto>> Handle(GetProductReviewQuery request, CancellationToken cancellationToken)
    {
        return await productreview.GetProductReview(request.LastSeenId, request.PageSize, cancellationToken);
    }
}
