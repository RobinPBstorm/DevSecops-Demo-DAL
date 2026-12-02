using Demo_DevSevcops_Garage.EF.DAL.Configs;
using Demo_DevSevcops_Garage.EF.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace Demo_DevSevcops_Garage.EF.DAL
{
    public class GarageContext : DbContext
    {
        private string _connectionString = "Data Source=PC_ROBIN_BSTORM;Database=DevSecops-Demo;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

        public DbSet<Proprietaire> Proprietaires { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration<Proprietaire>(new ProprietaireConfig());
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connectionString);
        }
    }
}
