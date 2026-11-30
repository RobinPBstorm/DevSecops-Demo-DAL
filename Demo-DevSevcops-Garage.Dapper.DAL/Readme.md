# Usage de Dapper

## Ajouter à la bibliothéque les packages nuget

packages:
 - Dapper
 - Microsoft.Data.SqlClient
	
## Création des entitès

```C#
```

## Création de l'interface

```C#
```

## Implémentons l'interface dans un repository

```C#
```

Usons de Dapper pour réaliser automatiquement le mapping de l'objet récupéré en entité
```C#
using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
{
    string sql = "SELECT * " +
                "FROM [Proprietaire];";

    return sqlConnection.Query<Proprietaire>(sql);
}
```