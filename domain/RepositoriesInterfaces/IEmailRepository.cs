using domain.Entities;

namespace domain.RepositoriesInterfaces;

public interface IEmailRepository
{
    Task<(IEnumerable<EmailList> emails, int totalRecords)> GetEmailsByContactIdAsync(EmailByContactFilter filter);
    Task<OperationResult> CreateEmailAsync(EmailCreate request);
    Task<OperationResult> DeleteEmailAsync(EmailDelete request);
}