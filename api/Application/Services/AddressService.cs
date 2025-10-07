using Application.DTO.Address;
using lib.on.middleware.Models;
using Domain.RepositoriesInterfaces;
using Domain.Entities;
using AutoMapper;

namespace Application.Services;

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
        var domainFilter = new AddressFilter
        {
            idCliente = filter.idCliente,
            page = filter.page,
            pageSize = filter.pageSize
        };

        var (addresses, totalRecords) = await addressRepository.GetAddressesByClientIdAsync(domainFilter);
        return new PaginatedResponse<AddressList>
        {
            List = addresses,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<PaginatedResponse<AddressByIdList>> GetAddressesByIdAsync(AddressByIdFilterRequestDto filter)
    {
        var domainFilter = new AddressByIdFilter
        {
            idDireccion = filter.idDireccion,
            page = filter.page,
            pageSize = filter.pageSize
        };

        var (addresses, totalRecords) = await addressRepository.GetAddressesByIdAsync(domainFilter);
        return new PaginatedResponse<AddressByIdList>
        {
            List = addresses,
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
