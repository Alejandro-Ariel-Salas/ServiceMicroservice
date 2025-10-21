using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Persistence.Configurations
{
    public class EventTypeServiceConfigurations : IEntityTypeConfiguration<EventTypeService>
    {
        public void Configure(EntityTypeBuilder<EventTypeService> entity)
        {
            entity.ToTable("EventTypeService");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                  .HasColumnType("integer")
                  .IsRequired();

            entity.Property(e => e.ServiceId)
                  .HasColumnType("integer")
                  .IsRequired();

            entity.Property(e => e.EventTypeId)
                  .HasColumnType("integer")
                  .IsRequired();

            entity.HasOne(e => e.Service)
                  .WithMany(s => s.EventTypes)
                  .HasForeignKey(e => e.ServiceId)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
