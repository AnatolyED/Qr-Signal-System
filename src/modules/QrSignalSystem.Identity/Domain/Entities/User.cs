namespace QrSignalSystem.Identity.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public bool IsBlocked { get; private set; }
    public DateTime CreatedAt { get; private set;  }
    public DateTime? LastLoginAt { get; private set;  }

    private User() { }

    public User(string email, string passwordHash)
    {
        if(string.IsNullOrWhiteSpace(email))
            throw new ArgumentNullException("Email is required", nameof(email));

        if(string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentNullException("Password hash is required", nameof(passwordHash));

        Id = Guid.NewGuid();
        Email = email;
        PasswordHash = passwordHash;
        IsBlocked = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void Block() => IsBlocked = true;

    public void Unblock() => IsBlocked = false;
    
    public void UpdateLastLogin() => LastLoginAt = DateTime.UtcNow;
    
    public void UpdatePassword(string newPasswordHash) => PasswordHash = newPasswordHash;
}