using Domain.Entities;
using Application.DTO.Phone;
using lib.on.middleware.Models;
using Domain.RepositoriesInterfaces;
using AutoMapper;

namespace Application.Services;

public class PhoneService : IPhoneService
{
    private readonly IPhoneRepository phoneRepository;
    private readonly IMapper mapper;

    public PhoneService(IPhoneRepository phoneRepository, IMapper mapper)
    {
        this.phoneRepository = phoneRepository;
        this.mapper = mapper;
    }

    public async Task<PaginatedResponse<PhoneList>> GetPhonesByContactIdAsync(PhoneByContactFilterRequestDto filter)
    {
        var domainFilter = new PhoneByContactFilter
        {
            idContacto = filter.idContacto,
            page = filter.page,
            pageSize = filter.pageSize
        };
        var (phones, totalRecords) = await phoneRepository.GetPhonesByContactIdAsync(domainFilter);
        return new PaginatedResponse<PhoneList>
        {
            List = phones,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<OperationResult> CreatePhoneAsync(PhoneCreate request)
    {
        return await phoneRepository.CreatePhoneAsync(request);
    }

    public async Task<OperationResult> DeletePhoneAsync(PhoneDelete request)
    {
        return await phoneRepository.DeletePhoneAsync(request);
    }
}