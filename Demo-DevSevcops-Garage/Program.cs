using Demo_DevSevcops_Garage.EF.DAL;
using Demo_DevSevcops_Garage.EF.DAL.Entities;
using Demo_DevSevcops_Garage.EF.DAL.Repositories;

GarageContext context = new GarageContext();
ProprietaireRepository proprietaireRepository = new ProprietaireRepository(context);

foreach (Proprietaire proprietaire in proprietaireRepository.GetAll())
{
    Console.WriteLine($"{proprietaire.Id} : {proprietaire.Nom}");
}

Proprietaire? proprietaire1 = proprietaireRepository.GetById(2);
if (proprietaire1 is not null)
{
    Console.WriteLine($"{proprietaire1.Id} : {proprietaire1.Nom}");
}
else
{
    Console.WriteLine("Propriétaire non trouvé");
}

//int newId = proprietaireRepository.Create(new Proprietaire()
//{
//    Prenom = "Paul",
//    Nom = "Deschamps",
//    Email = "Paul.Deschamps@hotmail.com",
//    Actif = true
//});

//proprietaire1 = proprietaireRepository.GetById(newId);
//if (proprietaire1 is not null)
//{
//    Console.WriteLine($"{proprietaire1.Id} : {proprietaire1.Nom}");
//}
//else
//{
//    Console.WriteLine("Propriétaire non trouvé");
//}

proprietaire1 = proprietaireRepository.GetById(21);
if (proprietaire1 is not null)
{
    Console.WriteLine($"{proprietaire1.Id} : {proprietaire1.Nom} {proprietaire1.Email}");
}
else
{
    Console.WriteLine("Propriétaire non trouvé");
}

proprietaire1.Email = "Paul.Deschamps@outlook.com";
if (proprietaireRepository.Update(21, proprietaire1))
{
    Console.WriteLine("La modification a bien été effectuée");
}

proprietaire1 = proprietaireRepository.GetById(21);
if (proprietaire1 is not null)
{
    Console.WriteLine($"{proprietaire1.Id} : {proprietaire1.Nom} {proprietaire1.Email}");
}
else
{
    Console.WriteLine("Propriétaire non trouvé");
}

if (proprietaireRepository.Delete(21))
{
    Console.WriteLine("La supression s'est bien effectuée");
}
else
{
    Console.WriteLine("Un probléme est survenu");
}

foreach (Proprietaire proprietaire in proprietaireRepository.GetAll())
{
    Console.WriteLine($"{proprietaire.Id} : {proprietaire.Nom}");
}