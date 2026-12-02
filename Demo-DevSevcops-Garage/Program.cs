using Demo_DevSevcops_Garage.Dapper.DAL.Entities;
using Demo_DevSevcops_Garage.Dapper.DAL.Repositories;

VoitureRepository repo = new VoitureRepository();
ProprietaireRepository proprioRepo = new ProprietaireRepository();

List<Voiture> voitures = repo.GetAll().ToList();
List<Proprietaire> proprietaires = proprioRepo.GetAll().ToList();


Console.WriteLine("----Toutes les voitures----");
foreach (Voiture voiture in voitures)
{
    Console.WriteLine($"{voiture}");
}

Console.WriteLine("\n----Toutes les voitures au dessus de 20.000 €----");
// Where => Renvoie la liste des éléments correspondant au prédicate
foreach (Voiture voiture in voitures.Where(v => v.Prix > 20000))
{
    Console.WriteLine($"{voiture}");
}

// Select => Construit une liste d'objet basé sur notre première liste (ici de voiture)
foreach(var item in voitures.Select(v => {
    var result = new
    {
        id = v.Id,
        marque = v.Marque
    };
    return result;
}))
{
    Console.WriteLine($"{item.id} : {item.marque}");
}

// Count => Donne le nombre d'élément correspondant au prédicate
Console.WriteLine($"Le nombre de voiture dont le prix est suppérieur à 20.000 € : {voitures.Count(v => v.Prix > 20000)}");

foreach (Proprietaire proprietaire in proprietaires)
{
    Console.WriteLine($"{proprietaire.Id}: {proprietaire.Prenom}");
}

// GroupJoin => "jointure" entre proprietaire et voiture => proprietaire posséde list<Voiture>
foreach (Proprietaire proprietaire in proprietaires.GroupJoin(
    voitures,
    proprio => proprio.Id,
    voiture => voiture.ProprietaireId,
    (proprio, voitures) =>
    {
        Proprietaire proprietaire = proprio;
        proprietaire.Voitures = voitures.ToList();
        return proprietaire;
    }))
{
    Console.WriteLine($"{proprietaire.Id}: {proprietaire.Prenom}");
    foreach(Voiture voiture in  proprietaire.Voitures)
    {
        Console.WriteLine($"\t{voiture}");
    }
}
