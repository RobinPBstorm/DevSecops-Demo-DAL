
using Demo_DevSevcops_Garage.Dapper.DAL.Entities;
using Demo_DevSevcops_Garage.Dapper.DAL.Repositories;

ProprietaireRepository repository = new ProprietaireRepository();

List<Proprietaire> proprietaires = repository.GetAll().ToList();

foreach(Proprietaire proprietaire in proprietaires)
{
    Console.WriteLine($"{proprietaire.Id} : {proprietaire.Nom} {proprietaire.Prenom}");
}