using Domain.Entities;
using Application.DTO.Email;
using lib.on.middleware.Models;

namespace Application.Services;

public interface IEmailService
{
    Task<PaginatedResponse<EmailList>> GetEmailsByContactIdAsync(EmailByContactFilterRequestDto filter);
    Task<OperationResult> CreateEmailAsync(EmailCreate request);
    Task<OperationResult> DeleteEmailAsync(EmailDelete request);
}