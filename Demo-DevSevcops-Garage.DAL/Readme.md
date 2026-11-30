# Rappel ADO

## Créer une bibliothéque pour récupérer les données via ADO

### 1. Installer les packets nuget pour contacter notre DB 

Rappel: 
 - soit Projet / Gérer les packages Nuget...
 - soit Clique droit sur le projet / Gérer les packages Nuget...

Librairie choisie:
 - Microsoft.Data.SqlClient

### 2. Création des entités (objet se rapprochant du modéle en DB)

exemple:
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

### 3. Préparation d'une interface pour les repository

Un squelette d'un repository avec les signatures des methodes attendues

```C#
public interface IRepositories<K,T>
    {
        K Create(T toInsert);
        IEnumerable<T> GetAll();
        T GetById(K id);
        bool Update(K  id, T toUpdate);
        bool Delete(K id);
    }
```

### 4. Implémenter cette interface dans un repository

Pour le fonctionnement d'un repository, on a besoin d'établir une connection:
```C#
private string _connectionString = "...";
...
using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
{
    ...
}
```

Une fois la connection établie, on doit créer une commande:

```C#
using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
{
    sqlCommand.CommandText = "SELECT * " +
                            "FROM [Proprietaire];";

    ...
}

```

En fonction de ce que l'on va recevoir, on va utiliser la bonne méthode pour éxecuter la requête:
```
sqlCommand.ExecuteScalar(); // renvoie un champs en retour
sqlCommand.ExecuteReader(); // renvoie une table qu'il faudra lire ligne par ligne
sqlCommand.ExecuteNonQuery(); // renvoie le nombre de ligne affectée
```

On crée un mapper pour transformer le sqlDataReader (retour d'un ExecuteReader) en une entité
```C#
public Proprietaire Mapper(IDataRecord record)
{
    return new Proprietaire()
    {
        Id = (int)record["Id"],
        Nom = (string)record["Nom"],
        Prenom = (string)record["Prenom"],
        Email = (string)record["Email"],
        Actif = (bool)record["Actif"]
    };
}
```

## Utiliser la bibliothéque qu'on a créer dans le projet qui l'exploite

### 1 . Indiquer la dépendance de la bibliothéque dans le projet
    
    clique droit sur le projet / ajouter / référence de projet ...

### 2 . On peut exploiter le repository qu'on a créé

```C#
using Demo_DevSevcops_Garage.DAL.Entities;
using Demo_DevSevcops_Garage.DAL.Repositories;

ProprietaireRepository repository = new ProprietaireRepository();

List<Proprietaire> proprietaires = repository.GetAll().ToList();

foreach(Proprietaire proprietaire in proprietaires)
{
    Console.WriteLine($"{proprietaire.Id} : {proprietaire.Nom} {proprietaire.Prenom}");
}
```