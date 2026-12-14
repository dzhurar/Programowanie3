using Biblioteka.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Biblioteka.Services
{
    public class SqlKategoriaRepository : IKategoriaRepository
    {
        private readonly string _connectionString;

        public SqlKategoriaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IReadOnlyList<Kategoria>> GetAllAsync()
        {
            var result = new List<Kategoria>();

            const string sql = """
                SELECT Id, Nazwa
                FROM dbo.Kategorie
                ORDER BY Nazwa;
                """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(new Kategoria
                {
                    Id = reader.GetInt32(0),
                    Nazwa = reader.GetString(1)
                });
            }

            return result;
        }

        public async Task<int> AddAsync(Kategoria kategoria)
        {
            const string sql = """
        INSERT INTO dbo.Kategorie (Nazwa)
        OUTPUT INSERTED.Id
        VALUES (@Nazwa);
        """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Nazwa", SqlDbType.NVarChar, 100).Value = kategoria.Nazwa;

            var id = await command.ExecuteScalarAsync();
            return Convert.ToInt32(id);
        }

        public async Task UpdateAsync(Kategoria kategoria)
        {
            const string sql = """
        UPDATE dbo.Kategorie
        SET Nazwa = @Nazwa
        WHERE Id = @Id;
        """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Nazwa", SqlDbType.NVarChar, 100).Value = kategoria.Nazwa;
            command.Parameters.Add("@Id", SqlDbType.Int).Value = kategoria.Id;

            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteAsync(int id)
        {
            const string sql = """
        DELETE FROM dbo.Kategorie
        WHERE Id = @Id;
        """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await command.ExecuteNonQueryAsync();
        }

        public async Task PrzeniesKsiazkiIUsunKategorieAsync(int zrodlowaKategoriaId, int docelowaKategoriaId)
        {
            if (zrodlowaKategoriaId == docelowaKategoriaId)
            {
                throw new ArgumentException("Kategoria źródłowa i docelowa muszą być różne.");
            }

            const string moveBooksSql = """
                UPDATE dbo.Ksiazki
                SET KategoriaId = @DocelowaKategoriaId
                WHERE KategoriaId = @ZrodlowaKategoriaId;
                """;

            const string deleteCategorySql = """
                DELETE FROM dbo.Kategorie
                WHERE Id = @ZrodlowaKategoriaId;
                """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();

            try
            {
                await using var moveCmd = new SqlCommand(moveBooksSql, connection, transaction);
                moveCmd.Parameters.Add("@DocelowaKategoriaId", SqlDbType.Int).Value = docelowaKategoriaId;
                moveCmd.Parameters.Add("@ZrodlowaKategoriaId", SqlDbType.Int).Value = zrodlowaKategoriaId;
                await moveCmd.ExecuteNonQueryAsync();

                await using var deleteCmd = new SqlCommand(deleteCategorySql, connection, transaction);
                deleteCmd.Parameters.Add("@ZrodlowaKategoriaId", SqlDbType.Int).Value = zrodlowaKategoriaId;
                await deleteCmd.ExecuteNonQueryAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IReadOnlyList<StatystykaKategorii>> GetStatystykiAsync()
        {
            var result = new List<StatystykaKategorii>();

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand("dbo.usp_StatystykiKategorii", connection);
            command.CommandType = CommandType.StoredProcedure;

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new StatystykaKategorii
                {
                    KategoriaId = reader.GetInt32(reader.GetOrdinal("KategoriaId")),
                    KategoriaNazwa = reader.GetString(reader.GetOrdinal("KategoriaNazwa")),
                    LiczbaKsiazek = reader.GetInt32(reader.GetOrdinal("LiczbaKsiazek")),
                    LiczbaPrzeczytanych = reader.GetInt32(reader.GetOrdinal("LiczbaPrzeczytanych"))
                });
            }

            return result;
        }
    }
}