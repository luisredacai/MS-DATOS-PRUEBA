using lib.on.middleware.Models;
using AutoMapper;
using api.Application.DTO.Contact;
using domain.Entities;
using domain.RepositoriesInterfaces;

namespace api.Application.Services;

public class ContactService : IContactService
{
    private readonly IContactRepository contactRepository;
    private readonly IMapper mapper;

    public ContactService(IContactRepository contactRepository, IMapper mapper)
    {
        this.contactRepository = contactRepository;
        this.mapper = mapper;
    }

    public async Task<PaginatedResponse<ContactList>> GetContactsByClientIdAsync(ContactFilterRequestDto filter)
    {
        ContactFilter domainFilter = new ContactFilter
        {
            idCliente = filter.idCliente,
            page = filter.page,
            pageSize = filter.pageSize
        };
        (IEnumerable<ContactList> contacts, int totalRecords) = await contactRepository.GetContactsByClientIdAsync(domainFilter);
        List<ContactList> contactList = contacts?.ToList() ?? new List<ContactList>();
        return new PaginatedResponse<ContactList>
        {
            List = contactList,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<PaginatedResponse<ContactByIdList>> GetContactsByIdAsync(ContactByIdFilterRequestDto filter)
    {
        ContactByIdFilter domainFilter = new ContactByIdFilter
        {
            idContacto = filter.idContacto,
            page = filter.page,
            pageSize = filter.pageSize
        };
        (IEnumerable<ContactByIdList> contacts, int totalRecords) = await contactRepository.GetContactsByIdAsync(domainFilter);
        List<ContactByIdList> contactList = contacts?.ToList() ?? new List<ContactByIdList>();
        return new PaginatedResponse<ContactByIdList>
        {
            List = contactList,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<OperationResult> CreateContactAsync(ContactCreate request)
    {
        return await contactRepository.CreateContactAsync(request);
    }

    public async Task<OperationResult> UpdateContactAsync(ContactUpdate request)
    {
        return await contactRepository.UpdateContactAsync(request);
    }

    public async Task<OperationResult> DeleteContactAsync(ContactDelete request)
    {
        return await contactRepository.DeleteContactAsync(request);
    }

    public async Task<OperationResult> UpdateContactAuthorizedAsync(ContactAuthorized request)
    {
        return await contactRepository.UpdateContactAuthorizedAsync(request);
    }
}