namespace GenerateAPIKeys.Models
{
    public class ApiKeyEntity
    {
        public string KeyId { get; set; } = default!;

        public byte[] KeyHash { get; set; } = default!;

        public string Description { get; set; } = default!;

        public string Scopes { get; set; } = default!;

        public int Status { get; set; } = default!;

        public DateTime CreatedUtc { get; set; }

        public DateTime? RevokedUtc { get; set; }

        public DateTime? LastUsedUtc { get; set; }


        public DateTime? ExpiresUtc { get; set; }

        public bool IsRevoked => RevokedUtc != null;
    }
}


