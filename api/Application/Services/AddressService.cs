using lib.on.middleware.Models;
using AutoMapper;
using api.Application.DTO.Address;
using domain.Entities;
using domain.RepositoriesInterfaces;

namespace api.Application.Services;

public class AddressService : IAddressService
{
    private readonly IAddressRepository addressRepository;
    private readonly IMapper mapper;

    public AddressService(IAddressRepository addressRepository, IMapper mapper)
    {
        this.addressRepository = addressRepository;
        this.mapper = mapper;
    }

    public async Task<PaginatedResponse<AddressList>> GetAddressesByClientIdAsync(AddressFilterRequestDto filter)
    {
        AddressFilter domainFilter = new AddressFilter
        {
            idCliente = filter.idCliente,
            page = filter.page,
            pageSize = filter.pageSize
        };

        (IEnumerable<AddressList> addresses, int totalRecords) = await addressRepository.GetAddressesByClientIdAsync(domainFilter);
        List<AddressList> addressList = addresses?.ToList() ?? new List<AddressList>();
        return new PaginatedResponse<AddressList>
        {
            List = addressList,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<PaginatedResponse<AddressByIdList>> GetAddressesByIdAsync(AddressByIdFilterRequestDto filter)
    {
        AddressByIdFilter domainFilter = new AddressByIdFilter
        {
            idDireccion = filter.idDireccion,
            page = filter.page,
            pageSize = filter.pageSize
        };

        (IEnumerable<AddressByIdList> addresses, int totalRecords) = await addressRepository.GetAddressesByIdAsync(domainFilter);
        List<AddressByIdList> addressList = addresses?.ToList() ?? new List<AddressByIdList>();
        return new PaginatedResponse<AddressByIdList>
        {
            List = addressList,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<OperationResult> CreateAddressAsync(AddressCreate request)
    {
        return await addressRepository.CreateAddressAsync(request);
    }

    public async Task<OperationResult> UpdateAddressAsync(AddressUpdate request)
    {
        return await addressRepository.UpdateAddressAsync(request);
    }

    public async Task<OperationResult> DeleteAddressAsync(AddressDelete request)
    {
        return await addressRepository.DeleteAddressAsync(request);
    }
}
