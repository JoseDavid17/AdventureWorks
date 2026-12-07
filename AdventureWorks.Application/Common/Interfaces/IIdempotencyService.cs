namespace AdventureWorks.Application.Common.Interfaces;

public record IdempotentResponse(int StatusCode, string ResponseBody);

public interface IIdempotencyService
{
    Task<bool> KeyExistsAsync(string key, CancellationToken cancellationToken);

    Task<IdempotentResponse?> GetResponseAsync(string key, CancellationToken cancellationToken);

    Task SaveResponseAsync(string key, string requestName, int statusCode, string responseBody, CancellationToken cancellationToken);
}
