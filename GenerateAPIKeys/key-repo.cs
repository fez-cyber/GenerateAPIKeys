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
                    KeyId = r.GetString(0),
                    KeyHash = (byte[])r["Hash"],
                    Scopes = r.GetString(2),
                    Status = r.GetInt32(3),
                    CreatedUtc = DateTime.Parse(r.GetString(4)),
                    ExpiresUtc = r.IsDBNull(5) ? null : DateTime.Parse(r.GetString(5)),
                    Description = r.IsDBNull(7) ? null : r.GetString(7)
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




