using Domain.Entities;
using Application.DTO.Contact;
using lib.on.middleware.Models;
using Domain.RepositoriesInterfaces;
using AutoMapper;

namespace Application.Services;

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
        var domainFilter = new ContactFilter
        {
            idCliente = filter.idCliente,
            page = filter.page,
            pageSize = filter.pageSize
        };
        var (contacts, totalRecords) = await contactRepository.GetContactsByClientIdAsync(domainFilter);
        return new PaginatedResponse<ContactList>
        {
            List = contacts,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<PaginatedResponse<ContactByIdList>> GetContactsByIdAsync(ContactByIdFilterRequestDto filter)
    {
        var domainFilter = new ContactByIdFilter
        {
            idContacto = filter.idContacto,
            page = filter.page,
            pageSize = filter.pageSize
        };
        var (contacts, totalRecords) = await contactRepository.GetContactsByIdAsync(domainFilter);
        return new PaginatedResponse<ContactByIdList>
        {
            List = contacts,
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