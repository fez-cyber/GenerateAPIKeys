using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using GenerateAPIKeys.Models;


namespace GenerateAPIKeys
{
    public sealed class ApiKeyRepository
    {
        private readonly string _connectionString;

        public ApiKeyRepository(string dbPath)
        {
            _connectionString = $"Data Source={dbPath}";
        }

        public void Insert(ApiKeyEntity key)
        {
            using var c = new SqliteConnection(_connectionString);
            c.Open();

            var cmd = c.CreateCommand();
            cmd.CommandText =
            """
        INSERT INTO ApiKeys
        (KeyId, KeyHash, Scopes, Status, CreatedUtc, ExpiresUtc, Description)
        VALUES ($id, $hash, $scopes, $status, $created, $expires, $desc)
        """;

            cmd.Parameters.AddWithValue("$id", key.KeyId);
            cmd.Parameters.AddWithValue("$hash", key.KeyHash);
            cmd.Parameters.AddWithValue("$scopes", key.Scopes);
            cmd.Parameters.AddWithValue("$status", key.Status);
            cmd.Parameters.AddWithValue("$created", key.CreatedUtc.ToString("O"));
            cmd.Parameters.AddWithValue("$expires", key.ExpiresUtc?.ToString("O"));
            cmd.Parameters.AddWithValue("$desc", key.Description);

            cmd.ExecuteNonQuery();
        }

        public IEnumerable<ApiKeyEntity> List()
        {
            using var c = new SqliteConnection(_connectionString);
            c.Open();

            var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT * FROM ApiKeys";

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                yield return new ApiKeyEntity
                {
                    KeyId = r.GetString(r.GetOrdinal("KeyId")),
                    KeyHash = (byte[])r["KeyHash"],
                    Scopes = r.GetString(r.GetOrdinal("Scopes")),
                    Status = r.GetInt32(r.GetOrdinal("Status")),
                    CreatedUtc = DateTime.Parse(r.GetString(r.GetOrdinal("CreatedUtc"))),
                    ExpiresUtc = r.IsDBNull(r.GetOrdinal("ExpiresUtc")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("ExpiresUtc"))),
                    Description = r.IsDBNull(r.GetOrdinal("Description")) ? null : r.GetString(r.GetOrdinal("Description"))
                };

            }
        }

        public void Revoke(string keyId)
        {
            using var c = new SqliteConnection(_connectionString);
            c.Open();

            var cmd = c.CreateCommand();
            cmd.CommandText =
                "UPDATE ApiKeys SET Status = 2 WHERE KeyId = $id";
            cmd.Parameters.AddWithValue("$id", keyId);
            cmd.ExecuteNonQuery();
        }
    }
}




