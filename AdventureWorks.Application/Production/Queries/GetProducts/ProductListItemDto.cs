namespace AdventureWorks.Application.Production.Queries.GetProducts
{
    public sealed record ProductListItemDto(int Id,string Name,string ProductNumber,decimal ListPrice,string? Color, string? Size);
}
