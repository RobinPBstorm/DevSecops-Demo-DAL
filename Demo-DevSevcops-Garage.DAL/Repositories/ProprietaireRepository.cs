using Demo_DevSevcops_Garage.DAL.Entities;
using Demo_DevSevcops_Garage.DAL.Interfaces;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Demo_DevSevcops_Garage.DAL.Repositories
{
    public class ProprietaireRepository : IRepositories<int, Proprietaire>
    {
        private string _connectionString = "Data Source=PC_ROBIN_BSTORM;Database=DevSecops-Demo;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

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

        public int Create(Proprietaire toInsert)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Proprietaire> GetAll()
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
                {
                    sqlCommand.CommandText = "SELECT * " +
                                            "FROM [Proprietaire];";

                    List<Proprietaire> proprietaires = new List<Proprietaire>();
                    SqlDataReader reader = sqlCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        // mapping
                        proprietaires.Add(Mapper(reader));
                    }
                    return proprietaires;
                }
            }
        }

        public Proprietaire? GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Update(int id, Proprietaire toUpdate)
        {
            throw new NotImplementedException();
        }
    }
}
