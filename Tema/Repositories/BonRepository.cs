using Dapper;
using Microsoft.Data.SqlClient;
using Tema.Models;
using System.Data;

namespace Tema.Repositories
{
    public class BonRepository : IBonRepository
    {
        private readonly string _connectionString;

        public BonRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<IEnumerable<Bon>> GetAllAsync()
        {
            using var connection = CreateConnection();
            var sql = @"SELECT b.*, g.* FROM Bon b 
                       INNER JOIN Ghiseu g ON b.IdGhiseu = g.Id 
                       ORDER BY b.CreatedAt DESC";
            
            return await connection.QueryAsync<Bon, Ghiseu, Bon>(sql, 
                (bon, ghiseu) => { bon.Ghiseu = ghiseu; return bon; }, 
                splitOn: "Id");
        }

        public async Task<Bon?> GetByIdAsync(int id)
        {
            using var connection = CreateConnection();
            var sql = @"SELECT b.*, g.* FROM Bon b 
                       INNER JOIN Ghiseu g ON b.IdGhiseu = g.Id 
                       WHERE b.Id = @Id";
            
            var result = await connection.QueryAsync<Bon, Ghiseu, Bon>(sql, 
                (bon, ghiseu) => { bon.Ghiseu = ghiseu; return bon; }, 
                new { Id = id },
                splitOn: "Id");
            
            return result.FirstOrDefault();
        }

        public async Task<int> AddAsync(Bon entity)
        {
            using var connection = CreateConnection();
            var sql = @"INSERT INTO Bon (IdGhiseu, Stare, CreatedAt, ModifiedAt) 
                       VALUES (@IdGhiseu, @Stare, @CreatedAt, @ModifiedAt);
                       SELECT CAST(SCOPE_IDENTITY() as int)";
            
            entity.CreatedAt = DateTime.Now;
            entity.ModifiedAt = DateTime.Now;
            
            return await connection.QuerySingleAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(Bon entity)
        {
            using var connection = CreateConnection();
            var sql = @"UPDATE Bon 
                       SET IdGhiseu = @IdGhiseu, Stare = @Stare, ModifiedAt = @ModifiedAt 
                       WHERE Id = @Id";
            
            entity.ModifiedAt = DateTime.Now;
            var affectedRows = await connection.ExecuteAsync(sql, entity);
            return affectedRows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = CreateConnection();
            var affectedRows = await connection.ExecuteAsync("DELETE FROM Bon WHERE Id = @Id", new { Id = id });
            return affectedRows > 0;
        }

        public async Task<bool> MarkAsInProgressAsync(int id)
        {
            using var connection = CreateConnection();
            var sql = "UPDATE Bon SET Stare = @Stare, ModifiedAt = @ModifiedAt WHERE Id = @Id";
            var affectedRows = await connection.ExecuteAsync(sql, new { 
                Id = id, 
                Stare = (int)StareEnum.InCursDePreluare, 
                ModifiedAt = DateTime.Now 
            });
            return affectedRows > 0;
        }

        public async Task<bool> MarkAsReceivedAsync(int id)
        {
            using var connection = CreateConnection();
            var sql = "UPDATE Bon SET Stare = @Stare, ModifiedAt = @ModifiedAt WHERE Id = @Id";
            var affectedRows = await connection.ExecuteAsync(sql, new { 
                Id = id, 
                Stare = (int)StareEnum.Preluat, 
                ModifiedAt = DateTime.Now 
            });
            return affectedRows > 0;
        }

        public async Task<bool> MarkAsClosedAsync(int id)
        {
            using var connection = CreateConnection();
            var sql = "UPDATE Bon SET Stare = @Stare, ModifiedAt = @ModifiedAt WHERE Id = @Id";
            var affectedRows = await connection.ExecuteAsync(sql, new { 
                Id = id, 
                Stare = (int)StareEnum.Inchis, 
                ModifiedAt = DateTime.Now 
            });
            return affectedRows > 0;
        }

        public async Task<IEnumerable<Bon>> GetBonuriByGhiseuAsync(int ghiseuId)
        {
            using var connection = CreateConnection();
            var sql = @"SELECT b.*, g.* FROM Bon b 
                       INNER JOIN Ghiseu g ON b.IdGhiseu = g.Id 
                       WHERE b.IdGhiseu = @GhiseuId 
                       ORDER BY b.CreatedAt DESC";
            
            return await connection.QueryAsync<Bon, Ghiseu, Bon>(sql, 
                (bon, ghiseu) => { bon.Ghiseu = ghiseu; return bon; }, 
                new { GhiseuId = ghiseuId },
                splitOn: "Id");
        }
    }
}