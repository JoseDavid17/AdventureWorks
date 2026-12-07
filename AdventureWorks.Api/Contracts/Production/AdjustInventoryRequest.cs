namespace AdventureWorks.Api.Contracts.Production;

public sealed record AdjustInventoryRequest(short LocationId, int QuantityAdjustment);

