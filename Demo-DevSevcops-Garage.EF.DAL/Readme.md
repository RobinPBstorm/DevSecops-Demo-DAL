# Entity Framework

## Création de la bibliothéque

## Installation des dépendances

nous avons besoin de:
 - Microsoft.EntityFrameworkCore
 - Microsoft.EntityFrameworkCore.SqlServer

## Défnition des Entities

```C#
public class Proprietaire
{
    public int Id { get; set; }
    public string Prenom { get; set; }
    public string Nom { get; set; }
    public string Email { get; set; }
    public bool Actif { get; set; }
}
```

## Pour la configuration en FluentAPI, je crée un fichier de configuration

La classe du fichier de configuration implémente l'interface **IEntityTypeConfiguration**

```C#
public class ProprietaireConfig : IEntityTypeConfiguration<Proprietaire>
{
    public void Configure(EntityTypeBuilder<Proprietaire> builder)
    {
        // Table
        builder.ToTable("Proprietaire");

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
```

## Nous avons créer un DbContext propore à notre projet

```C#
public class GarageContext : DbContext
{
}
```

Nous lui donnons la liste des collections d'entity utilisés dans notre application
```C#
public class GarageContext : DbContext
{
        public DbSet<Proprietaire> Proprietaires { get; set; }
}
```

Nous lui indiquons de prendre les fichiers de configuration de notre assembly
```C#
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // si on souhaite le faire fichier par fichier
    //modelBuilder.ApplyConfiguration<Proprietaire>(new ProprietaireConfig());

    modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
}
```

Nous allons aussi rajouter la configuration de départ avec la connectionString
```C#
public class GarageContext : DbContext
{
    ...
    private string _connectionString = "...";

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(_connectionString);
    }

}
```

# Utilisation de cette bibliothéque dans notre projet console

## Rajouter les références de projets sur notre projet console

clique droit sur le projet / ajouter / Références de projet ...

cocher les références des projets que vous souhaitez ajouter.

## Création d'une instance de context et des repository que l'on va utiliser

``` C#
// dans notre program.cs

GarageContext context = new GarageContext();
ProprietaireRepository proprietaireRepository = new ProprietaireRepository(context);
```

## Implémenter les fonctions de nos repository puis les appeler dans le program.cs
```C#
// dans program.cs

foreach (Proprietaire proprietaire in proprietaireRepository.GetAll())
{
    Console.WriteLine($"{proprietaire.Id} : {proprietaire.Nom}");
}
```

```C#
// dans proprietaireRepository

public IEnumerable<Proprietaire> GetAll()
{
    return _context.Proprietaires
        .Where(p => p.Actif);
}
```

# Bonus:

## Voir les querys crées par EF

Sur les IQueryable de linq:
```C#
var query = _context.Proprietaires
        .Where(p => p.Actif);

Console.WriteLine(query.ToQueryString());
```

De manière plus générale; on peut configurer nos dbContext pour voir les query dans la console
```C#
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.UseSqlServer(_connectionString)
        .LogTo(
            Console.WriteLine, // les sortie d'EF vont dans la console
            LogLevel.Information // filtre les sortie sur le niveau information
        );
}
```