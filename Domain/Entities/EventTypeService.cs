namespace Domain.Entities
{
    public class EventTypeService
    {
        public required int Id { get; set; }
        public required int EventTypeId { get; set; }
        public required int ServiceId { get; set; }

        public Service Service { get; set; }
    }
}
