using Domain.Common;
using Domain.Entities;
using Domain.RepositoriesInterfaces;
using Infrastructure.Exceptions;
using Infrastructure.Persistence;
using Infrastructure.Utils;
using static Infrastructure.Utils.StoredProcedureNames;

namespace Infrastructure.Repositories;

public sealed class AddressRepository : IAddressRepository
{
    private readonly IDapperWrapper dapperWrapper;

    public AddressRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
    }

    public async Task<(IEnumerable<AddressList> addresses, int totalRecords)> GetAddressesByClientIdAsync(AddressFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        string parametros = StoredProcedureUtil.FormatParameters(
            filter.idCliente,
            filter.page,
            filter.pageSize
        );
        object parameters = new { parametros, indice = Indexes.IndexNull };

        try
        {
            (IEnumerable<AddressList> addresses, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<AddressList, int>(AddressStore.SpAddressByClientId, parameters);

            return (addresses ?? Enumerable.Empty<AddressList>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetAddresses, ex);
        }
    }

    public async Task<(IEnumerable<AddressByIdList> addresses, int totalRecords)> GetAddressesByIdAsync(AddressByIdFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        string parametros = StoredProcedureUtil.FormatParameters(
            filter.idDireccion,
            filter.page,
            filter.pageSize
        );
        object parameters = new { parametros, indice = Indexes.IndexNull };

        try
        {
            (IEnumerable<AddressByIdList> addresses, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<AddressByIdList, int>(AddressStore.SpAddressById, parameters);

            return (addresses ?? Enumerable.Empty<AddressByIdList>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetAddresses, ex);
        }
    }

    public async Task<OperationResult> CreateAddressAsync(AddressCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        string parametros = StoredProcedureUtil.FormatParameters(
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

        object parameters = new { parametros, indice = Indexes.Index10 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(AddressStore.SpAddress, parameters);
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

        string parametros = StoredProcedureUtil.FormatParameters(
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

        object parameters = new { parametros, indice = Indexes.Index20 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(AddressStore.SpAddress, parameters);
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

        string parametros = StoredProcedureUtil.FormatParameters(request.idDireccion, request.usuarioModificacion);
        object parameters = new { parametros, indice = Indexes.Index30 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(AddressStore.SpAddress, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.DeleteAddress, ex);
        }
    }
}