using lib.on.middleware.Models;
using AutoMapper;
using api.Application.DTO.Phone;
using domain.Entities;
using domain.RepositoriesInterfaces;

namespace api.Application.Services;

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
        PhoneByContactFilter domainFilter = new PhoneByContactFilter
        {
            idContacto = filter.idContacto,
            page = filter.page,
            pageSize = filter.pageSize
        };
        (IEnumerable<PhoneList> phones, int totalRecords) = await phoneRepository.GetPhonesByContactIdAsync(domainFilter);
        List<PhoneList> phoneList = phones?.ToList() ?? new List<PhoneList>();
        return new PaginatedResponse<PhoneList>
        {
            List = phoneList,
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