using Domain.Entities;
using Application.DTO.Contact;
using lib.on.middleware.Models;

namespace Application.Services;

public interface IContactService
{
    Task<PaginatedResponse<ContactList>> GetContactsByClientIdAsync(ContactFilterRequestDto filter);
    Task<PaginatedResponse<ContactByIdList>> GetContactsByIdAsync(ContactByIdFilterRequestDto filter);
    Task<OperationResult> CreateContactAsync(ContactCreate request);
    Task<OperationResult> UpdateContactAsync(ContactUpdate request);
    Task<OperationResult> DeleteContactAsync(ContactDelete request);
    Task<OperationResult> UpdateContactAuthorizedAsync(ContactAuthorized request);
}