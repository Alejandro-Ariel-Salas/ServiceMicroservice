using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructure.Persistence.Configurations
{
    public class ProviderConfigurations : IEntityTypeConfiguration<Provider>
    {
        public void Configure(EntityTypeBuilder<Provider> entity)
        {
            entity.ToTable("Provider");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Id)
                  .HasColumnType("integer")
                  .IsRequired();

            entity.Property(p => p.Name)
                  .HasColumnType("varchar(100)")
                  .IsRequired();

            entity.Property(p => p.PhoneNumber)
                  .HasColumnType("varchar(15)")
                  .IsRequired();

            entity.Property(p => p.Email)
                  .HasColumnType("varchar(255)")
                  .IsRequired();

            entity.Property(p => p.Address)
                  .HasColumnType("varchar(255)")
                  .IsRequired();

            entity.Property(p => p.CreatedAt)
                  .HasColumnType("datetime")
                  .IsRequired();

            entity.Property(p => p.UpdatedAt)
                  .HasColumnType("datetime");
        }
    }
}
