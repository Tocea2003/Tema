using Dapper;
using Microsoft.Data.SqlClient;
using Tema.Models;
using System.Data;

namespace Tema.Repositories
{
    public class GhiseuRepository : IGhiseuRepository
    {
        private readonly string _connectionString;

        public GhiseuRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<IEnumerable<Ghiseu>> GetAllAsync()
        {
            using var connection = CreateConnection();
            return await connection.QueryAsync<Ghiseu>("SELECT * FROM Ghiseu ORDER BY Denumire");
        }

        public async Task<IEnumerable<Ghiseu>> GetActiveGhiseeAsync()
        {
            using var connection = CreateConnection();
            return await connection.QueryAsync<Ghiseu>("SELECT * FROM Ghiseu WHERE Activ = 1 ORDER BY Denumire");
        }

        public async Task<Ghiseu?> GetByIdAsync(int id)
        {
            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Ghiseu>("SELECT * FROM Ghiseu WHERE Id = @Id", new { Id = id });
        }

        public async Task<int> AddAsync(Ghiseu entity)
        {
            using var connection = CreateConnection();
            var sql = @"INSERT INTO Ghiseu (Cod, Denumire, Descriere, Icon, Activ) 
                       VALUES (@Cod, @Denumire, @Descriere, @Icon, @Activ);
                       SELECT CAST(SCOPE_IDENTITY() as int)";
            return await connection.QuerySingleAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(Ghiseu entity)
        {
            using var connection = CreateConnection();
            var sql = @"UPDATE Ghiseu 
                       SET Cod = @Cod, Denumire = @Denumire, Descriere = @Descriere, 
                           Icon = @Icon, Activ = @Activ 
                       WHERE Id = @Id";
            var affectedRows = await connection.ExecuteAsync(sql, entity);
            return affectedRows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = CreateConnection();
            var affectedRows = await connection.ExecuteAsync("DELETE FROM Ghiseu WHERE Id = @Id", new { Id = id });
            return affectedRows > 0;
        }

        public async Task<bool> MarkAsActiveAsync(int id)
        {
            using var connection = CreateConnection();
            var affectedRows = await connection.ExecuteAsync("UPDATE Ghiseu SET Activ = 1 WHERE Id = @Id", new { Id = id });
            return affectedRows > 0;
        }

        public async Task<bool> MarkAsInactiveAsync(int id)
        {
            using var connection = CreateConnection();
            var affectedRows = await connection.ExecuteAsync("UPDATE Ghiseu SET Activ = 0 WHERE Id = @Id", new { Id = id });
            return affectedRows > 0;
        }
    }
}