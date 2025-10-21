namespace Domain.Entities
{
    public class ServiceOffering
    {
        public required int Id { get; set; }
        public required int ProviderId { get; set; }
        public required int ServiceId { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required decimal ProviderPrice { get; set; }
        public required decimal Client_Price { get; set; }

        public Provider? Provider { get; set; }
        public Service? Service { get; set; }
        public List<EventServiceContract> EventContracts { get; set; }
    }
}
