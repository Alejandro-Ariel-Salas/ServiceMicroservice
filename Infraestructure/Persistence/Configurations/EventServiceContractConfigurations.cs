using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Persistence.Configurations
{
    public class EventServiceContractConfigurations : IEntityTypeConfiguration<EventServiceContract>
    {
        public void Configure(EntityTypeBuilder<EventServiceContract> entity)
        {
            entity.ToTable("EventServiceContract");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                  .HasColumnType("integer")
                  .IsRequired();

            entity.Property(e => e.ContractedPrice)
                  .HasColumnType("decimal(18,2)")
                  .IsRequired();

            entity.Property(e => e.Status)
                  .HasColumnType("varchar(50)")
                  .IsRequired();

            entity.Property(e => e.PaymentDueDate)
                  .HasColumnType("datetime")
                  .IsRequired();

            entity.Property(e => e.ContractDeadline)
                  .HasColumnType("datetime")
                  .IsRequired();

            entity.Property(e => e.EventId)
                  .HasColumnType("integer")
                  .IsRequired();

            entity.Property(e => e.ServiceOfferingId)
                  .HasColumnType("integer")
                  .IsRequired();

            entity.Property(e => e.ServiceId)
                  .HasColumnType("integer")
                  .IsRequired();

            entity.HasOne(e => e.ServiceOffering)
                  .WithMany(so => so.EventContracts)
                  .HasForeignKey(e => e.ServiceOfferingId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Service)
                  .WithMany(so => so.EventContracts)
                  .HasForeignKey(e => e.ServiceId)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
