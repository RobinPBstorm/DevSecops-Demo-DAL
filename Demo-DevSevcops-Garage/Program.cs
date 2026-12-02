using Demo_DevSevcops_Garage.Dapper.DAL.Entities;
using Demo_DevSevcops_Garage.Dapper.DAL.Repositories;

VoitureRepository repo = new VoitureRepository();
List<Voiture> voitures = repo.GetAll().ToList();

foreach(Voiture voiture in voitures)
{
    Console.WriteLine($"{voiture}");
}

int newId = repo.Create(new Voiture()
{
    Marque = "BYD",
    Modele = "Dolphin",
    Prix = 29990M,
    ProprietaireId = 2
});

Voiture? voiture1 = repo.GetById(newId);

if (voiture1 is not null)
{
    Console.WriteLine($"{voiture1}");
}
else
{
    Console.WriteLine($"Voiture id {newId} non trouvée");
}

if (repo.Delete(16))
{
    Console.WriteLine("La voiture a bien été supprimée");
}
else
{
    Console.WriteLine("Il n'y avait pas de voiture à supprimer");
}

voiture1 = repo.GetById(17);

if (voiture1 is not null)
{
    Console.WriteLine($"{voiture1}");
}
else
{
    Console.WriteLine($"Voiture id {17} non trouvée");
}

voiture1.Marque = "Tank";
voiture1.Modele = "BatMobile";

if (repo.Update(voiture1.Id, voiture1))
{
    Console.WriteLine("La voiture a bien été modifié");
}
else
{
    Console.WriteLine("Erreur dans la modification");
}

voiture1 = repo.GetById(17);

if (voiture1 is not null)
{
    Console.WriteLine($"{voiture1}");
}
else
{
    Console.WriteLine($"Voiture id {17} non trouvée");
}

ProprietaireRepository ProprioRepo = new ProprietaireRepository();
foreach (Proprietaire proprietaire in ProprioRepo.GetAll())
{
    Console.WriteLine($"{proprietaire.Id} : {proprietaire.Nom} {proprietaire.Prenom} avec {proprietaire.Voitures.Count()} voiture(s)");
}

Proprietaire? proprietaire1 = ProprioRepo.GetByIdWithVoiture(2);

if (proprietaire1 is not null)
{
    Console.WriteLine($"{proprietaire1?.Id} : {proprietaire1?.Nom} {proprietaire1?.Prenom} avec {proprietaire1?.Voitures.Count()} voiture(s)");
    foreach(Voiture voiture in proprietaire1?.Voitures)
    {
        Console.WriteLine($"\t{voiture}");
    }
}