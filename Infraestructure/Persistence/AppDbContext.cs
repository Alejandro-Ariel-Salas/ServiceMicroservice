using Domain.Entities;
using Infraestructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<EventTypeService> EventTypes { get; set; }
        public DbSet<EventServiceContract> EventsContract { get; set; }
        public DbSet<Provider> providers { get; set; }
        public DbSet<Service> services { get; set; }
        public DbSet<ServiceOffering> servicesOffering { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new EventServiceContractConfigurations());
            modelBuilder.ApplyConfiguration(new EventTypeServiceConfigurations());
            modelBuilder.ApplyConfiguration(new ProviderConfigurations());
            modelBuilder.ApplyConfiguration(new ServiceConfigurations());
            modelBuilder.ApplyConfiguration(new ServiceOfferingConfigurations());
        }
    }
}
