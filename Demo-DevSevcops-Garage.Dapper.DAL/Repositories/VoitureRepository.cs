using Dapper;
using Demo_DevSevcops_Garage.Dapper.DAL.Entities;
using Demo_DevSevcops_Garage.Dapper.DAL.Interfaces;
using Microsoft.Data.SqlClient;

namespace Demo_DevSevcops_Garage.Dapper.DAL.Repositories
{
    public class VoitureRepository : IRepositories<int, Voiture>
    {
        private string _connectionString = "Data Source=PC_ROBIN_BSTORM;Database=DevSecops-Demo;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

        public int Create(Voiture toInsert)
        {
            using SqlConnection sqlConnection = new SqlConnection(_connectionString);

            string sql = "INSERT INTO [Voiture] ([Marque], [Modele], [Prix], [ProprietaireId]) " +
                "OUTPUT [inserted].[Id] " +
                "VALUES (@Marque, @Modele, @Prix, @ProprietaireId);";

            return sqlConnection.QuerySingleOrDefault<int>(
                sql,
                new { toInsert.Marque, toInsert.Modele, toInsert.Prix, toInsert.ProprietaireId }
            );
        }

        public bool Delete(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(_connectionString);

            string sql = "DELETE FROM [Voiture] " +
                "WHERE [Id] = @Id;";

            int nbRow = sqlConnection.Execute(
                sql,
                new { Id = id }
            );
            return nbRow == 1;
        }

        public IEnumerable<Voiture> GetAll()
        {
            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            
            string sql = "SELECT * " +
                "FROM [Voiture];";

            return sqlConnection.Query<Voiture>(sql);
        }

        public Voiture? GetById(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(_connectionString);

            string sql = "SELECT * " +
                "FROM [Voiture] " +
                "WHERE [Id] = @Id;";

            return sqlConnection.QueryFirstOrDefault<Voiture>(
                sql,
                new { Id = id }
            );
        }

        public bool Update(int id, Voiture toUpdate)
        {
            using SqlConnection sqlConnection = new SqlConnection(_connectionString);

            string sql = "UPDATE [Voiture] " +
                "SET [Marque] = @Marque," +
                "[Modele] = @Modele, " +
                "[Prix] = @Prix, " +
                "[ProprietaireId] = @ProprietaireId " +
                "WHERE [Id] = @Id;";

            int nbRow = sqlConnection.Execute(
                sql,
                new { 
                    Id = id, 
                    toUpdate.Marque, 
                    toUpdate.Modele, 
                    toUpdate.Prix, 
                    toUpdate.ProprietaireId 
                }
            );
            return nbRow == 1;
        }
    }
}
