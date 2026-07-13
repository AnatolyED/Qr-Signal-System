namespace QrSignalSystem.Identity.Contracts.Interfaces;

public interface IAuditLogService
{
    Task LogCustomAsync(Guid? userId, string action, string entityType, string? entityId, string? description, string? ipAddress, CancellationToken cancellationToken = default);
    Task LogUserRegisteredAsync(Guid userId, string email, string? ipAddress, CancellationToken cancellationToken = default);
    Task LogProfileUpdatedAsync(Guid userId, string changes, string? ipAddress, CancellationToken cancellationToken = default);
    Task LogQrCreatedAsync(Guid userId, Guid qrId, string qrType, string? ipAddress, CancellationToken cancellationToken = default);
    Task LogCompanyCreatedAsync(Guid userId, Guid companyId, string companyName, string? ipAddress, CancellationToken cancellationToken = default);
    Task LogEmployeeInvitedAsync(Guid userId, Guid companyId, Guid invitedUserId, string role, string? ipAddress, CancellationToken cancellationToken = default);
    Task LogEmployeeRemovedAsync(Guid userId, Guid companyId, Guid removedUserId, string? ipAddress, CancellationToken cancellationToken = default);
}