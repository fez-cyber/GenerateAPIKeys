using System;
using System.Security.Cryptography;
using System.Text.Json;
using GenerateAPIKeys.Models;
using Microsoft.AspNetCore.WebUtilities;

namespace GenerateAPIKeys
{
    public sealed class ApiKeyService
    {
        private readonly ApiKeyRepository _repo;
        private readonly byte[] _masterKey;

        public ApiKeyService(ApiKeyRepository repo)
        {
            _repo = repo;
            _masterKey = MasterKeyProvider.GetOrCreate();
        }

        public CreatedApiKey Create(
            string[] scopes,
            int ttlDays,
            string? description)
        {
            var keyId = Convert.ToHexString(
                RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();

            var secret = RandomNumberGenerator.GetBytes(32);

            using var hmac = new HMACSHA256(_masterKey);
            var hash = hmac.ComputeHash(secret);

            _repo.Insert(new ApiKeyEntity
            {
                KeyId = keyId,
                KeyHash = hash,
                Scopes = JsonSerializer.Serialize(scopes),
                Status = 1,
                CreatedUtc = DateTime.UtcNow,
                ExpiresUtc = DateTime.UtcNow.AddDays(ttlDays),
                Description = description
            });

            return new CreatedApiKey(
                keyId,
                $"llm_sk_{keyId}.{WebEncoders.Base64UrlEncode(secret)}");
        }
    }
}







