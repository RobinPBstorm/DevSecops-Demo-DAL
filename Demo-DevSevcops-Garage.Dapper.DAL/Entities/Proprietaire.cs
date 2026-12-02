using System;
using System.Collections.Generic;
using System.Text;

namespace Demo_DevSevcops_Garage.Dapper.DAL.Entities
{
    public class Proprietaire
    {
        public int Id { get; set; }
        public string Prenom { get; set; }
        public string Nom { get; set; }
        public string Email { get; set; }
        public bool Actif { get; set; }

        public List<Voiture> Voitures { get; set; } = new List<Voiture>();
    }
}
