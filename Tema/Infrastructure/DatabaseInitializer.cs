using Microsoft.Data.SqlClient;
using FluentMigrator.Runner;

namespace Tema.Infrastructure
{
    public class DatabaseInitializer
    {
        private readonly string _connectionString;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DatabaseInitializer> _logger;

        public DatabaseInitializer(string connectionString, IServiceProvider serviceProvider, ILogger<DatabaseInitializer> logger)
        {
            _connectionString = connectionString;
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            try
            {
                // Extrage numele bazei de date din connection string
                var builder = new SqlConnectionStringBuilder(_connectionString);
                var databaseName = builder.InitialCatalog;
                var masterConnectionString = _connectionString.Replace($"Database={databaseName}", "Database=master");

                // Creeaza baza de date daca nu exista
                await CreateDatabaseIfNotExistsAsync(masterConnectionString, databaseName);

                // Ruleaza migrarile
                RunMigrations();

                _logger.LogInformation("Baza de date a fost initializata cu succes");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la initializarea bazei de date");
                throw;
            }
        }

        private async Task CreateDatabaseIfNotExistsAsync(string masterConnectionString, string databaseName)
        {
            await using var connection = new SqlConnection(masterConnectionString);
            await connection.OpenAsync();

            var checkDatabaseSql = $@"
                IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{databaseName}')
                BEGIN
                    CREATE DATABASE [{databaseName}]
                END";

            await using var command = new SqlCommand(checkDatabaseSql, connection);
            await command.ExecuteNonQueryAsync();

            _logger.LogInformation("Baza de date '{DatabaseName}' verificata/creata cu succes", databaseName);
        }

        private void RunMigrations()
        {
            using var scope = _serviceProvider.CreateScope();
            var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
            runner.MigrateUp();
            
            _logger.LogInformation("Migrarile au fost executate cu succes");
        }
    }
}