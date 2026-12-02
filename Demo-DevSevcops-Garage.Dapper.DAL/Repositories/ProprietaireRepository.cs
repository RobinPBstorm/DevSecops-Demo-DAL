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
        public Proprietaire? GetByIdWithVoiture(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * " +
                    "FROM[V_Proprietaire] p " +
                    "LEFT JOIN[Voiture] v " +
                        "ON p.[Id] = v.[ProprietaireId] " +
                    "WHERE p.[Id] = @Id;";

                var result = sqlConnection.Query<Proprietaire, Voiture, Proprietaire>(
                    sql,
                    (proprietaire, voiture) =>
                    {
                        proprietaire.Voitures = [voiture];
                        return proprietaire;
                    },
                    new { Id = id }
                );

                return result.GroupBy(proprio => proprio.Id)
                            .Select( grp =>
                            {
                                Proprietaire proprio = grp.First();
                                proprio.Voitures = grp.SelectMany(item => item.Voitures)
                                    .Where(voiture => voiture is not null)
                                    .ToList();
                                return proprio;
                            }
                        ).SingleOrDefault();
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
