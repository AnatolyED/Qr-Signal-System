using System.Security.Cryptography;

namespace QrSignalSystem.Identity.Domain.Entities;

public class RefreshToken
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Token { get; private set; }
    public string JwtId { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsRevoked { get; private set; }
    public string? ReplacedByToken { get; private set;  }

    private RefreshToken() { }

    public RefreshToken(Guid userId, string jwtId, int expirationDays = 7)
    {
        if(userId == Guid.Empty)
            throw new ArgumentException("UserId is required", nameof(userId));

        if(string.IsNullOrWhiteSpace(jwtId))
            throw new ArgumentException("JwtId is required", nameof(jwtId));

        Id = Guid.NewGuid();
        UserId = userId;
        Token = GenerateToken();
        JwtId = jwtId;
        ExpiresAt = DateTime.UtcNow.AddDays(expirationDays);
        CreatedAt = DateTime.UtcNow;
        IsRevoked = false;
    }

    private string GenerateToken()
    {
        byte[] bytes = new byte[32];

        using var rng = RandomNumberGenerator.Create();

        rng.GetBytes(bytes);

        return Convert.ToBase64String(bytes);
    }

    public bool IsValid()
        => !IsRevoked && ExpiresAt > DateTime.UtcNow;

    public void Revoke()
    {
        if (IsRevoked)
            throw new InvalidOperationException("Token is already revoked");

        IsRevoked = true;
    }

    public void TokenReplacement(string newTokenId)
    {
        if (IsRevoked)
            throw new InvalidOperationException("Cannot replace revoked token");

        Revoke();

        ReplacedByToken = newTokenId;
    }
}