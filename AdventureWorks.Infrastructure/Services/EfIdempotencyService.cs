using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Infrastructure.Persistence;
using AdventureWorks.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Infrastructure.Services
{
    public class EfIdempotencyService(AdventureWorksScaffoldedDbContext context) : IIdempotencyService
    {
        public async Task<bool> KeyExistsAsync(string key, CancellationToken cancellationToken)
        {
            return await context.IdempotencyKeys
                .AnyAsync(x => x.Key == key, cancellationToken);
        }

        public async Task<IdempotentResponse?> GetResponseAsync(string key, CancellationToken cancellationToken)
        {
            var record = await context.IdempotencyKeys
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Key == key, cancellationToken);

            if (record is null) return null;

            return new IdempotentResponse(record.StatusCode, record.ResponseBody);
        }

        public async Task SaveResponseAsync(string key, string requestName, int statusCode, string responseBody, CancellationToken cancellationToken)
        {
            var record = new IdempotencyKey
            {
                Id = Guid.NewGuid(),
                Key = key,
                RequestName = requestName,
                StatusCode = statusCode,
                ResponseBody = responseBody,
                CreatedAtUtc = DateTime.UtcNow
            };

            context.IdempotencyKeys.Add(record);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
