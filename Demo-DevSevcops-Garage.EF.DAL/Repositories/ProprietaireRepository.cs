using Demo_DevSevcops_Garage.EF.DAL.Entities;
using Demo_DevSevcops_Garage.EF.DAL.Interfaces;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Demo_DevSevcops_Garage.EF.DAL.Repositories
{
    public class ProprietaireRepository : IRepositories<int, Proprietaire>
    {
        private GarageContext _context;

        public ProprietaireRepository(GarageContext context)
        {
            _context = context;
        }

        public int Create(Proprietaire toInsert)
        {
            // Rajoute le propriétaire à la collection de EF
            EntityEntry<Proprietaire> created =  _context.Proprietaires.Add(toInsert);

            // Appliquer les changements gardés du côté C# vers la partie DB
            _context.SaveChanges();

            return created.Entity.Id;

        }

        public bool Delete(int id)
        {
            Proprietaire? proprietaireToDelete = GetById(id);

            if (proprietaireToDelete is null)
            {
                return false;
            }

            // Remove renvoie une erreur en cas de trigger
            _context.Proprietaires.Remove(proprietaireToDelete);
            _context.SaveChanges();

            return true;
        }

        public IEnumerable<Proprietaire> GetAll()
        {
            return _context.Proprietaires
                .Where(p => p.Actif);
        }

        public Proprietaire? GetById(int id)
        {
            return _context.Proprietaires
                    .Where(p => p.Actif)
                    .FirstOrDefault(p => p.Id == id);

            // ou

            //return _context.Proprietaires
            //          .Where(p => p.Actif)
            //          .SingleOrDefault(p => p.Id == id);

            // ou

            //return _context.Proprietaires
            //      .Where(p => p.Actif)
            //      .Find(id);
        }

        public bool Update(int id, Proprietaire toUpdate)
        {
            Proprietaire? proprietaireUpdated = GetById(id);

            if (proprietaireUpdated is null)
            {
                return false;
            }

            proprietaireUpdated.Nom = toUpdate.Nom;
            proprietaireUpdated.Prenom = toUpdate.Prenom;
            proprietaireUpdated.Email = toUpdate.Email;
            proprietaireUpdated.Actif = toUpdate.Actif;

            _context.Proprietaires.Update(proprietaireUpdated);
            _context.SaveChanges();

            return true;
        }
    }
}
