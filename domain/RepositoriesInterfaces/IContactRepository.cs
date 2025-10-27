using System.Threading.Tasks;
using System.Collections.Generic;
using Domain.Entities;

namespace Domain.RepositoriesInterfaces;

public interface IContactRepository
{
    Task<(IEnumerable<ContactList> contacts, int totalRecords)> GetContactsByClientIdAsync(ContactFilter filter);
    Task<(IEnumerable<ContactByIdList> contacts, int totalRecords)> GetContactsByIdAsync(ContactByIdFilter filter);
    Task<OperationResult> CreateContactAsync(ContactCreate request);
    Task<OperationResult> UpdateContactAsync(ContactUpdate request);
    Task<OperationResult> DeleteContactAsync(ContactDelete request);
    Task<OperationResult> UpdateContactAuthorizedAsync(ContactAuthorized request);
}