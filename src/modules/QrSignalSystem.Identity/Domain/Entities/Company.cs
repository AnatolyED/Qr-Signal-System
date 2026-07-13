namespace QrSignalSystem.Identity.Domain.Entities;

public class Company
{
    public Guid Id { get; private set; }
    public Guid OwnerId { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public string? LogoUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<CompanyMember> _members = new();
    public IReadOnlyCollection<CompanyMember> Members => _members.AsReadOnly();

    private Company() { }

    public Company(Guid ownerId, string name)
    {
        if (ownerId == Guid.Empty)
            throw new ArgumentException("OwnerId is required", nameof(ownerId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));

        Id = Guid.NewGuid();
        OwnerId = ownerId;
        Name = name.Trim();
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateInfo(string? description, string? logoUrl)
    {
        Description = description?.Trim();
        LogoUrl = logoUrl?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public CompanyMember AddEmployee(Guid userId, string role)
    {
        if (_members.Any(m => m.UserId == userId))
            throw new InvalidOperationException($"User {userId} is already a member");

        if (userId == OwnerId)
            throw new InvalidOperationException("Owner cannot be added as employee");

        var member = new CompanyMember(Id, userId, role);
        
        _members.Add(member);

        UpdatedAt = DateTime.UtcNow;

        return member;
    }

    public void RemoveEmployee(Guid userId)
    {
        var member = _members.FirstOrDefault(m => m.UserId == userId);

        if (member == null)
            throw new InvalidOperationException($"User {userId} is not a member");

        if (member.Role == "Owner")
            throw new InvalidOperationException("Cannot remove owner");

        _members.Remove(member);

        UpdatedAt = DateTime.UtcNow;
    }

    public CompanyMember GetMemberByUserId(Guid userId)
        => _members.FirstOrDefault(m => m.UserId == userId) ?? throw new InvalidOperationException($"User {userId} is not a member");

    public bool HasMember(Guid userId) 
        => _members.Any(m => m.UserId == userId);
}