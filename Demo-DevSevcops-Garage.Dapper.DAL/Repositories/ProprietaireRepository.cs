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
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                string sql = "INSERT INTO [Proprietaire] " +
                            "([Prenom], [Nom], [Email]) " +
                            "OUTPUT inserted.[Id] " +
                            "VALUES (@Prenom, @Nom, @Email);";

                return sqlConnection.QuerySingleOrDefault<int>(
                    sql,
                    new { toInsert.Prenom, toInsert.Nom, toInsert.Email }
                );
            }
        }


        public IEnumerable<Proprietaire> GetAll()
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * " +
                            "FROM [V_Proprietaire];";

                return sqlConnection.Query<Proprietaire>(sql);
            }
        }

        public Proprietaire? GetById(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * " +
                            "FROM [V_Proprietaire] " +
                            "WHERE [Id] = @Id;";

                return sqlConnection.QuerySingleOrDefault<Proprietaire>(
                    sql,
                    new { Id = id }
                );
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM [Proprietaire] " +
                            "WHERE [Id] = @Id;";

                int nbRow = sqlConnection.Execute(sql, new { Id = id });
                return nbRow == 1;
            }
        }

        public bool Update(int id, Proprietaire toUpdate)
        {
            throw new NotImplementedException();
        }
    }
}
