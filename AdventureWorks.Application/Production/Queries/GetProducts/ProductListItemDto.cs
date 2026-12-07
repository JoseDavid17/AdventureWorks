namespace AdventureWorks.Application.Products.Queries.GetProducts
{
    public sealed record ProductListItemDto(int Id,string Name,string ProductNumber,decimal ListPrice,string? Color, string? Size);
}
