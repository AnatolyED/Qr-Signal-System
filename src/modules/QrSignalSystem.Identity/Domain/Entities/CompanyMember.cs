namespace QrSignalSystem.Identity.Domain.Entities;

public class CompanyMember 
{
    public Guid Id { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid UserId { get; private set;  }
    public string Role { get; private set;  }
    public DateTime JoinedAt { get; private set; }

    private CompanyMember() { }

    public CompanyMember(Guid companyId, Guid userId, string role)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("CompanyId is required", nameof(companyId));

        if (userId == Guid.Empty)
            throw new ArgumentException("UserId is required", nameof(userId));

        if (string.IsNullOrWhiteSpace(role))
            throw new ArgumentException("Role is required", nameof(role));

        Id = Guid.NewGuid();
        CompanyId = companyId;
        UserId = userId;
        Role = role.Trim();
        JoinedAt = DateTime.UtcNow;
    }

    public void ChangeRole(string role)
        => Role = role ?? throw new ArgumentException("Role is required",nameof(role));
}