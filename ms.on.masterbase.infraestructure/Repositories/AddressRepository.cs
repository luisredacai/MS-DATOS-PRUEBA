using Domain.Common;
using Domain.Entities;
using Domain.RepositoriesInterfaces;
using Infrastructure.Persistence;
using Infrastructure.Utils;
using Infrastructure.Exceptions;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Infrastructure.Repositories;

public sealed class AddressRepository : IAddressRepository
{
    private const string StoredProcedureName = "usp_direccion";
    private const int GetAddressesIndex = 10;
    private const int GetAddressByIdIndex = 20;
    private const int CreateAddressIndex = 30;
    private const int UpdateAddressIndex = 40;
    private const int DeleteAddressIndex = 50;

    private readonly IDapperWrapper dapperWrapper;

    public AddressRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
    }

    public async Task<(List<AddressList> addresses, int totalRecords)> GetAddressesListAsync(AddressFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var parametros = StoredProcedureUtil.FormatParameters(filter.numeroDocumento, filter.page, filter.pageSize);
        var parameters = new { parametros, indice = GetAddressesIndex };

        try
        {
            (IEnumerable<AddressList> addresses, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<AddressList, int>(StoredProcedureName, parameters);

            return (addresses?.ToList() ?? new List<AddressList>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetAddresses, ex);
        }
    }

    public async Task<(List<AddressByIdList> addresses, int totalRecords)> GetAddressesByIdAsync(AddressByIdFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var parametros = StoredProcedureUtil.FormatParameters(filter.idDireccion, filter.page, filter.pageSize);
        var parameters = new { parametros, indice = GetAddressByIdIndex };

        try
        {
            (IEnumerable<AddressByIdList> addresses, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<AddressByIdList, int>(StoredProcedureName, parameters);

            return (addresses?.ToList() ?? new List<AddressByIdList>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetAddresses, ex);
        }
    }

    public async Task<OperationResult> CreateAddressAsync(AddressCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var parametros = StoredProcedureUtil.FormatParameters(
            request.idTipoDireccion,
            request.idTipoVia,
            request.nombreVia,
            request.numeroVia,
            request.piso,
            request.numeroDpto,
            request.manzana,
            request.lote,
            request.idUbigeo,
            request.referencia,
            request.latitud,
            request.longitud,
            request.estado,
            request.usuarioCreacion,
            request.idCliente,
            request.estadoDetalle
        );

        var parameters = new { parametros, indice = CreateAddressIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.CreateAddress, ex);
        }
    }

    public async Task<OperationResult> UpdateAddressAsync(AddressUpdate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var parametros = StoredProcedureUtil.FormatParameters(
            request.idDireccion,
            request.idTipoDireccion,
            request.idTipoVia,
            request.nombreVia,
            request.numeroVia,
            request.piso,
            request.numeroDpto,
            request.manzana,
            request.lote,
            request.idUbigeo,
            request.referencia,
            request.latitud,
            request.longitud,
            request.estado,
            request.usuarioModificacion
        );

        var parameters = new { parametros, indice = UpdateAddressIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateAddress, ex);
        }
    }

    public async Task<OperationResult> DeleteAddressAsync(AddressDelete request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var parametros = StoredProcedureUtil.FormatParameters(request.idDireccion, request.usuarioModificacion);
        var parameters = new { parametros, indice = DeleteAddressIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.DeleteAddress, ex);
        }
    }
}
