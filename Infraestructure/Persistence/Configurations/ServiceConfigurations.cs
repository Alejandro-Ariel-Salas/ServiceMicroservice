using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Persistence.Configurations
{
    public class ServiceConfigurations : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> entity)
        {
            entity.ToTable("Service");
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Id)
                  .HasColumnType("integer")
                  .IsRequired();

            entity.Property(s => s.Name)
                  .HasColumnType("varchar(100)")
                  .IsRequired();

            entity.Property(s => s.Description)
                  .HasColumnType("varchar(255)");

            entity.Property(s => s.BasePrice)
                  .HasColumnType("decimal(18,2)")
                  .IsRequired();
        }
    }
}
