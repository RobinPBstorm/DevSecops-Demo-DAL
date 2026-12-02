using Demo_DevSevcops_Garage.EF.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo_DevSevcops_Garage.EF.DAL.Configs
{
    public class ProprietaireConfig : IEntityTypeConfiguration<Proprietaire>
    {
        public void Configure(EntityTypeBuilder<Proprietaire> builder)
        {
            // Table
            builder.ToTable(
                "Proprietaire", 
                tb => tb.UseSqlOutputClause(false) // à rajouter en cas de trigger sinon la supression peut renvoyer une erreur
            );

            // Primary Key
            builder.HasKey(p => p.Id)
                .HasName("Pk_Proprietaire");

            // Columns
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd();

            builder.Property(p => p.Prenom)
                .HasColumnName("Prenom")
                .HasMaxLength(100)
                .IsUnicode() // NVARCHAR
                .IsRequired();

            builder.Property(p => p.Nom)
                .HasColumnName("Nom")
                .HasMaxLength(100)
                .IsUnicode()
                .IsRequired();

            builder.Property(p => p.Email)
                .HasColumnName("Email")
                .HasMaxLength(355)
                .IsUnicode()
                .IsRequired();

            builder.Property(p => p.Actif)
                .HasColumnName("Actif")
                .HasDefaultValue(true);
        }
    }
}
