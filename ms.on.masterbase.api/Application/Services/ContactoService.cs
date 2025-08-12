using Domain.Entities;
using Application.DTO.Contacto;
using lib.on.middleware.Models;
using Domain.RepositoriesInterfaces;
using AutoMapper;

namespace Application.Services;

public class ContactoService : IContactoService
{
    private readonly IContactoRepository contactoRepository;
    private readonly IMapper mapper;

    public ContactoService(IContactoRepository contactoRepository, IMapper mapper)
    {
        this.contactoRepository = contactoRepository;
        this.mapper = mapper;
    }

    public async Task<PaginatedResponse<ContactoListResponseDto>> GetContactosListAsync(ContactoFilterRequestDto filter)
    {
        var domainFilter = new ContactoFilter
        {
            numeroDocumento = filter.numeroDocumento,
            page = filter.page,
            pageSize = filter.pageSize
        };
        var (contactos, totalRecords) = await contactoRepository.GetContactosListAsync(domainFilter);
        return new PaginatedResponse<ContactoListResponseDto>
        {
            List = contactos,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<PaginatedResponse<ContactoByIdListResponseDto>> GetContactosByIdAsync(ContactoByIdFilterRequestDto filter)
    {
        var domainFilter = new ContactoByIdFilter
        {
            idContacto = filter.idContacto,
            page = filter.page,
            pageSize = filter.pageSize
        };
        var (contactos, totalRecords) = await contactoRepository.GetContactosByIdAsync(domainFilter);
        return new PaginatedResponse<ContactoByIdListResponseDto>
        {
            List = contactos,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<OperationResult> CreateContactoAsync(ContactoCreateRequestDto request)
    {
        return await contactoRepository.CreateContactoAsync(request);
    }

    public async Task<OperationResult> UpdateContactoAsync(ContactoUpdateRequestDto request)
    {
        return await contactoRepository.UpdateContactoAsync(request);
    }

    public async Task<OperationResult> DeleteContactoAsync(ContactoDeleteRequestDto request)
    {
        return await contactoRepository.DeleteContactoAsync(request);
    }

    public async Task<OperationResult> UpdateContactoAutorizadoAsync(ContactoAutorizadoRequestDto request)
    {
        return await contactoRepository.UpdateContactoAutorizadoAsync(request);
    }
}