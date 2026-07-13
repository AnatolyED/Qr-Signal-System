namespace QrSignalSystem.Identity.Domain.Entities;

public class AuditLog
{
    public Guid Id { get; private set; }
    public Guid? UserId { get; private set; }
    public string Action { get; private set; }
    public string EntityType { get; private set; }
    public string? EntityId { get; private set; }
    public string? Description { get; private set; }
    public string? IpAddress { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private AuditLog() { }

    private AuditLog(
        Guid? userId,
        string action,
        string entityType,
        string? entityId,
        string? description,
        string? ipAddress)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Action = action;
        EntityType = entityType;
        EntityId = entityId;
        Description = description;
        IpAddress = ipAddress;
        CreatedAt = DateTime.UtcNow;
    }

    public static AuditLog CustomLog(
        Guid? userId,
        string action,
        string entityType,
        string? entityId,
        string? description,
        string? ipAddress) 
        => new AuditLog(userId, action, entityType, entityId, description, ipAddress);

    public static AuditLog UserRegistered(Guid userId, string email, string? ipAddress)
        => new AuditLog(
            userId: userId,
            action: "UserRegistered",
            entityType: "User",
            entityId: userId.ToString(),
            description: $"User registered with email: {email}",
            ipAddress: ipAddress);

    public static AuditLog ProfileUpdated(Guid userId, string changes, string? ipAddress)
        => new AuditLog(
            userId: userId,
            action: "ProfileUpdated",
            entityType: "Account",
            entityId: userId.ToString(),
            description: $"Profile updated: {changes}",
            ipAddress: ipAddress);

    public static AuditLog QrCreated(Guid userId, Guid qrId, string qrType, string? ipAddress)
        => new AuditLog(
            userId: userId,
            action: "QrCreated",
            entityType: "QrCode",
            entityId: qrId.ToString(),
            description: $"QR Code created: {qrType}",
            ipAddress: ipAddress);

    public static AuditLog CompanyCreated(
        Guid userId,
        Guid companyId,
        string companyName,
        string? ipAddress) => new AuditLog(
            userId: userId,
            action: "CompanyCreated",
            entityType: "Company",
            entityId: companyId.ToString(),
            description: $"Company created: {companyName}",
            ipAddress: ipAddress);

    public static AuditLog EmployeeInvited(
        Guid userId,
        Guid companyId,
        Guid invitedUserId,
        string role,
        string? ipAddress
        ) => new AuditLog(
            userId: userId,
            action: "EmployeeInvite",
            entityType: "CompanyMember",
            entityId: $"{companyId}:{invitedUserId}",
            description: $"User: {invitedUserId}, invited to the company: {companyId}",
            ipAddress: ipAddress);

    public static AuditLog EmployeeRemoved(
        Guid userId,
        Guid companyId,
        Guid removedUserId,
        string? ipAddress
        ) => new AuditLog(
            userId: userId,
            action: "EmployeeRemove",
            entityType: "CompanyMember",
            entityId: $"{companyId}:{removedUserId}",
            description: $"User: {removedUserId}, removed to the compnay: {companyId}",
            ipAddress: ipAddress
            );
}