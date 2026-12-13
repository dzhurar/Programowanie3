using Biblioteka.Models;
using Microsoft.Data.SqlClient;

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
    }
}