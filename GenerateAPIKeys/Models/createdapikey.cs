namespace GenerateAPIKeys.Models
{
    public sealed record CreatedApiKey(
    string KeyId,
    string PlaintextKey
    );
}

