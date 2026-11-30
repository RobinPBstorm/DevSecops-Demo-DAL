
//using Demo_DevSevcops_Garage.DAL.Entities;
using Demo_DevSevcops_Garage.Dapper.DAL.Entities;
using Demo_DevSevcops_Garage.Dapper.DAL.Repositories;
using Microsoft.Data.SqlClient;

ProprietaireRepository repository = new ProprietaireRepository();

List<Proprietaire> proprietaires = repository.GetAll().ToList();

foreach(Proprietaire proprietaire in proprietaires)
{
    Console.WriteLine($"{proprietaire.Id} : {proprietaire.Nom} {proprietaire.Prenom}");
}


int newId = repository.Create(new Proprietaire() { Prenom = "Axel", Nom = "Gobelet", Email = "Axel.Gobelet1@gmail.com" });

Proprietaire? proprietaire1 = repository.GetById(newId);
if (proprietaire1 is not null)
{
    Console.WriteLine($"{proprietaire1?.Id} : {proprietaire1?.Nom} {proprietaire1?.Prenom}");
}
else
{
    Console.WriteLine("Propriétaire non trouvé");
}

if (repository.Delete(newId))
{
    Console.WriteLine("La supression a réussi");
}
else
{
    Console.WriteLine("Aucune ligne n'a été supprimé");
}

proprietaire1 = repository.GetById(newId);
if (proprietaire1 is not null)
{
    Console.WriteLine($"{proprietaire1?.Id} : {proprietaire1?.Nom} {proprietaire1?.Prenom}");
}
else
{
    Console.WriteLine("Propriétaire non trouvé");
}