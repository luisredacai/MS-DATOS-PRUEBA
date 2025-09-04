using System.Threading.Tasks;
using System.Collections.Generic;
using Domain.Entities;

namespace Domain.RepositoriesInterfaces;

public interface IContactRepository
{
    Task<(List<ContactList> contacts, int totalRecords)> GetContactsByClientIdAsync(ContactFilter filter);
    Task<(List<ContactByIdList> contacts, int totalRecords)> GetContactsByIdAsync(ContactByIdFilter filter);
    Task<OperationResult> CreateContactAsync(ContactCreate request);
    Task<OperationResult> UpdateContactAsync(ContactUpdate request);
    Task<OperationResult> DeleteContactAsync(ContactDelete request);
    Task<OperationResult> UpdateContactAuthorizedAsync(ContactAuthorized request);
}