using System.Collections.Concurrent;

namespace BackEnd;

public class TokenRevocationService
{
    private readonly ConcurrentDictionary<string, DateTimeOffset> revokedTokens = new();

    public void Revoke(string tokenId, DateTimeOffset expiresAt)
    {
        revokedTokens[tokenId] = expiresAt;
    }

    public bool IsRevoked(string tokenId)
    {
        if (!revokedTokens.TryGetValue(tokenId, out var expiresAt))
            return false;

        // Remove expired entries.
        if (expiresAt <= DateTimeOffset.UtcNow)
        {
            revokedTokens.TryRemove(tokenId, out _);
            return false;
        }

        return true;
    }
}