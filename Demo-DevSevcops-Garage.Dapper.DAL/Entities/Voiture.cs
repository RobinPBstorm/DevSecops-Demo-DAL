namespace Demo_DevSevcops_Garage.Dapper.DAL.Entities
{
    public class Voiture
    {
        public int Id { get; set; }
        public string Marque { get; set; }
        public string Modele { get; set; }
        public decimal Prix { get; set; }
        public int ProprietaireId { get; set; }

        public override string ToString()
        {
            return $"{Id} : {Marque} {Modele} {Prix}";
        }
    }
}
