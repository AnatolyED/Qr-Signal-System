using QrSignalSystem.Identity.Contracts.Interfaces;
using QrSignalSystem.Identity.Domain.Entities;
using QrSignalSystem.Identity.Domain.Interfaces;

namespace QrSignalSystem.Identity.Infrastructure.Services;

public class AuditLogService(IAuditLogRepository auditLogRepository) : IAuditLogService
{
    private readonly IAuditLogRepository _auditLogRepository = auditLogRepository;

    public async Task LogCustomAsync(Guid? userId, string action, string entityType, string? entityId, string? description, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var auditLog = AuditLog.CustomLog(userId, action, entityType, entityId, description, ipAddress);
        
        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
    }

    public async Task LogUserRegisteredAsync(Guid userId, string email, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var auditLog = AuditLog.UserRegistered(userId, email, ipAddress);
        
        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
    }

    public async Task LogProfileUpdatedAsync(Guid userId, string changes, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var auditLog = AuditLog.ProfileUpdated(userId, changes, ipAddress);

        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
    }

    public async Task LogQrCreatedAsync(Guid userId, Guid qrId, string qrType, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var auditLog = AuditLog.QrCreated(userId, qrId, qrType, ipAddress);

        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
    }

    public async Task LogCompanyCreatedAsync(Guid userId, Guid companyId, string companyName, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var auditLog = AuditLog.CompanyCreated(userId, companyId, companyName, ipAddress);

        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
    }

    public async Task LogEmployeeInvitedAsync(Guid userId, Guid companyId, Guid invitedUserId, string role, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var auditLog = AuditLog.EmployeeInvited(userId, companyId, invitedUserId, role, ipAddress);

        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
    }

    public async Task LogEmployeeRemovedAsync(Guid userId, Guid companyId, Guid removedUserId, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var auditLog = AuditLog.EmployeeRemoved(userId, companyId, removedUserId, ipAddress);

        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
    }
}