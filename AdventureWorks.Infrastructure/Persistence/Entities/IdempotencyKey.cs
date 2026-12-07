namespace AdventureWorks.Infrastructure.Persistence.Entities
{
    public partial class IdempotencyKey
    {
        public Guid Id { get; set; }
        public string Key { get; set; } = null!;
        public string RequestName { get; set; } = null!;
        public int StatusCode { get; set; }
        public string ResponseBody { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }
    }
}
