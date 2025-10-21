using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Persistence.Configurations
{
    public class ServiceOfferingConfigurations : IEntityTypeConfiguration<ServiceOffering>
    {
        public void Configure(EntityTypeBuilder<ServiceOffering> entity)
        {
            entity.ToTable("ServiceOffering");
            entity.HasKey(so => so.Id);

            entity.Property(so => so.Id)
                  .HasColumnType("integer")
                  .IsRequired();

            entity.Property(so => so.Name)
                  .HasColumnType("varchar(100)")
                  .IsRequired();

            entity.Property(so => so.Description)
                  .HasColumnType("varchar(255)")
                  .IsRequired();

            entity.Property(so => so.ProviderPrice)
                  .HasColumnType("decimal(18,2)")
                  .IsRequired();

            entity.Property(so => so.Client_Price)
                  .HasColumnType("decimal(18,2)")
                  .IsRequired();

            entity.Property(so => so.ProviderId)
                  .IsRequired();

            entity.Property(so => so.ServiceId)
                  .IsRequired();

            entity.HasOne(so => so.Provider)
                  .WithMany(p => p.ServiceOfferings)
                  .HasForeignKey(so => so.ProviderId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(so => so.Service)
                  .WithMany(s => s.ServiceOfferings)
                  .HasForeignKey(so => so.ServiceId)
                  .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
