using Dapper;
using Demo_DevSevcops_Garage.Dapper.DAL.Entities;
using Demo_DevSevcops_Garage.Dapper.DAL.Interfaces;
using Microsoft.Data.SqlClient;

namespace Demo_DevSevcops_Garage.Dapper.DAL.Repositories
{
    public class ProprietaireRepository : IRepositories<int, Proprietaire>
    {
        private string _connectionString = "Data Source=PC_ROBIN_BSTORM;Database=DevSecops-Demo;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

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
                string sql = "SELECT * " +
                            "FROM [Proprietaire];";

                return sqlConnection.Query<Proprietaire>(sql);
            }
        }

        public Proprietaire GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Update(int id, Proprietaire toUpdate)
        {
            throw new NotImplementedException();
        }
    }
}
