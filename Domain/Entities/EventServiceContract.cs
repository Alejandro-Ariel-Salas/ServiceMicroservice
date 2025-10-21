namespace Domain.Entities
{
    public class EventServiceContract
    {
        public required int Id { get; set; }
        public required int EventId { get; set; }
        public required int ServiceOfferingId { get; set; }
        public required decimal ContractedPrice { get; set; }
        public required string Status { get; set; }
        public required DateTime PaymentDueDate { get; set; }
        public required DateTime ContractDeadline { get; set; }
        public required int ServiceId { get; set; }

        public Service Service { get; set; }
        public ServiceOffering ServiceOffering { get; set; }
    }
}
