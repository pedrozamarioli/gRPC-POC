namespace GrpcClient.Models
{
    public class EntityUpdatedEvent
    {
        public string Action { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public int EntityId { get; set; }
        public DateTime EventTime { get; set; }
        public int PersonId { get; set; }
        public string? Json { get; set; } = string.Empty;
    }
}
