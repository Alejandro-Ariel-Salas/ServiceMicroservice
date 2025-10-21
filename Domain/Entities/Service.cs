namespace Domain.Entities
{
    public class Service
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required decimal BasePrice { get; set; }

        public List<ServiceOffering> ServiceOfferings { get; set; }
        public List<EventTypeService> EventTypes { get; set; }
        public List<EventServiceContract> EventContracts { get; set; }
    }
}
