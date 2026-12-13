using System.Data;
using Biblioteka.Models;
using Microsoft.Data.SqlClient;

namespace Biblioteka.Services
{
    public class SqlKsiazkaRepository : IKsiazkaRepository
    {
        private readonly string _connectionString;

        public SqlKsiazkaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IReadOnlyList<Ksiazka>> GetAllAsync()
        {
            var result = new List<Ksiazka>();

            const string sql = """
                SELECT k.Id, k.Tytul, k.Autor, k.RokWydania, k.KategoriaId, k.Przeczytana, kat.Nazwa AS KategoriaNazwa
                FROM dbo.Ksiazki AS k
                INNER JOIN dbo.Kategorie AS kat ON k.KategoriaId = kat.Id
                ORDER BY k.Id;
                """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(MapKsiazka(reader));
            }

            return result;
        }

        public async Task<Ksiazka?> GetByIdAsync(int id)
        {
            const string sql = """
                SELECT k.Id, k.Tytul, k.Autor, k.RokWydania, k.KategoriaId, k.Przeczytana, kat.Nazwa AS KategoriaNazwa
                FROM dbo.Ksiazki AS k
                INNER JOIN dbo.Kategorie AS kat ON k.KategoriaId = kat.Id
                WHERE k.Id = @Id;
                """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapKsiazka(reader);
            }

            return null;
        }

        public async Task<IReadOnlyList<Ksiazka>> SearchAsync(string? fraza)
        {
            if (string.IsNullOrWhiteSpace(fraza))
            {
                return await GetAllAsync();
            }

            var result = new List<Ksiazka>();
            string wzorzecSql = $"%{fraza.Trim()}%";

            const string sql = """
            SELECT k.Id, k.Tytul, k.Autor, k.RokWydania, k.KategoriaId, k.Przeczytana, kat.Nazwa AS KategoriaNazwa
            FROM dbo.Ksiazki AS k
            INNER JOIN dbo.Kategorie AS kat ON k.KategoriaId = kat.Id
            WHERE k.Tytul LIKE @fraza OR k.Autor LIKE @fraza
            ORDER BY k.Id;
            """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@fraza", SqlDbType.NVarChar, 202).Value = wzorzecSql;

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(MapKsiazka(reader));
            }

            return result;
        }

        public async Task<IReadOnlyList<Ksiazka>> GetFilteredAsync(int? kategoriaId, string? fraza)
        {
            var result = new List<Ksiazka>();

            var sql = """
        SELECT k.Id, k.Tytul, k.Autor, k.RokWydania, k.KategoriaId, k.Przeczytana, kat.Nazwa AS KategoriaNazwa
        FROM dbo.Ksiazki AS k
        INNER JOIN dbo.Kategorie AS kat ON k.KategoriaId = kat.Id
        WHERE 1 = 1
        """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand();
            command.Connection = connection;

            if (kategoriaId.HasValue && kategoriaId.Value > 0)
            {
                sql += " AND k.KategoriaId = @KategoriaId";
                command.Parameters.Add("@KategoriaId", SqlDbType.Int).Value = kategoriaId.Value;
            }

            if (!string.IsNullOrWhiteSpace(fraza))
            {
                sql += " AND (k.Tytul LIKE @fraza OR k.Autor LIKE @fraza)";
                command.Parameters.Add("@fraza", SqlDbType.NVarChar, 202).Value = $"%{fraza.Trim()}%";
            }

            sql += " ORDER BY k.Id;";
            command.CommandText = sql;

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(MapKsiazka(reader));
            }

            return result;
        }

        public async Task<int> AddAsync(Ksiazka k)
        {
            const string sql = """
                INSERT INTO dbo.Ksiazki (Tytul, Autor, RokWydania, KategoriaId, Przeczytana)
                OUTPUT INSERTED.Id
                VALUES (@Tytul, @Autor, @RokWydania, @KategoriaId, @Przeczytana);
                """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            FillParameters(command, k, includeId: false);

            var insertedId = await command.ExecuteScalarAsync();
            return Convert.ToInt32(insertedId);
        }

        public async Task UpdateAsync(Ksiazka k)
        {
            const string sql = """
                UPDATE dbo.Ksiazki
                SET Tytul = @Tytul,
                    Autor = @Autor,
                    RokWydania = @RokWydania,
                    KategoriaId = @KategoriaId,
                    Przeczytana = @Przeczytana
                WHERE Id = @Id;
                """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            FillParameters(command, k, includeId: true);

            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteAsync(int id)
        {
            const string sql = """
                DELETE FROM dbo.Ksiazki
                WHERE Id = @Id;
                """;

            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await command.ExecuteNonQueryAsync();
        }

        private static void FillParameters(SqlCommand command, Ksiazka k, bool includeId)
        {
            command.Parameters.Add("@Tytul", SqlDbType.NVarChar, 200).Value = k.Tytul;
            command.Parameters.Add("@Autor", SqlDbType.NVarChar, 150).Value = k.Autor;
            command.Parameters.Add("@RokWydania", SqlDbType.Int).Value =
                k.RokWydania.HasValue ? k.RokWydania.Value : DBNull.Value;
            command.Parameters.Add("@KategoriaId", SqlDbType.Int).Value = k.KategoriaId;
            command.Parameters.Add("@Przeczytana", SqlDbType.Bit).Value = k.Przeczytana;

            if (includeId)
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = k.Id;
            }
        }

        private static Ksiazka MapKsiazka(SqlDataReader reader)
        {
            int rokOrdinal = reader.GetOrdinal("RokWydania");
            int katNazwaOrdinal = reader.GetOrdinal("KategoriaNazwa");

            return new Ksiazka
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Tytul = reader.GetString(reader.GetOrdinal("Tytul")),
                Autor = reader.GetString(reader.GetOrdinal("Autor")),
                RokWydania = reader.IsDBNull(rokOrdinal) ? null : reader.GetInt32(rokOrdinal),
                KategoriaId = reader.GetInt32(reader.GetOrdinal("KategoriaId")),
                Przeczytana = reader.GetBoolean(reader.GetOrdinal("Przeczytana")),
                KategoriaNazwa = reader.IsDBNull(katNazwaOrdinal) ? string.Empty : reader.GetString(katNazwaOrdinal)
            };
        }
    }
}