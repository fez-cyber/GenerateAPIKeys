using Microsoft.Data.Sqlite;
using System.IO;

namespace GenerateAPIKeys
{
    public static class DatabaseInitializer
    {
        public static void Initialize(string dbPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

            using var connection =
                new SqliteConnection($"Data Source={dbPath}");

            connection.Open();

            var cmd = connection.CreateCommand();
            cmd.CommandText =
            """
        CREATE TABLE IF NOT EXISTS ApiKeys (
            KeyId TEXT PRIMARY KEY,
            KeyHash BLOB NOT NULL,
            Scopes TEXT NOT NULL,
            Status INTEGER NOT NULL,
            CreatedUtc TEXT NOT NULL,
            ExpiresUtc TEXT,
            LastUsedUtc TEXT,
            Description TEXT
        );
        """;

            cmd.ExecuteNonQuery();
        }
    }
}






