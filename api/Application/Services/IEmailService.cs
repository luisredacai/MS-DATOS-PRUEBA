using lib.on.middleware.Models;
using api.Application.DTO.Email;
using domain.Entities;

namespace api.Application.Services;

public interface IEmailService
{
    Task<PaginatedResponse<EmailList>> GetEmailsByContactIdAsync(EmailByContactFilterRequestDto filter);
    Task<OperationResult> CreateEmailAsync(EmailCreate request);
    Task<OperationResult> DeleteEmailAsync(EmailDelete request);
}