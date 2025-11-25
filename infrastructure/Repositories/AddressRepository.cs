using infrastructure.Exceptions;
using static infrastructure.Utils.StoredProcedureNames;
using domain.Entities;
using domain.RepositoriesInterfaces;
using domain.Common;
using infrastructure.Persistence;
using infrastructure.Utils;

namespace infrastructure.Repositories;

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
            filter.IdCliente,
            filter.Page,
            filter.PageSize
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
            filter.IdDireccion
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
            request.IdTipoDireccion,
            request.IdTipoVia,
            request.Alias,
            request.NombreDireccion,
            request.NombreVia,
            request.NumeroVia,
            request.Piso,
            request.NumeroDpto,
            request.Manzana,
            request.Lote,
            request.IdUbigeo,
            request.Referencia,
            request.Latitud,
            request.Longitud,
            request.Estado,
            request.UsuarioCreacion,
            request.IdCliente,
            request.EstadoDetalle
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
            request.IdDireccion,
            request.IdTipoDireccion,
            request.IdTipoVia,
            request.Alias,
            request.NombreDireccion,
            request.NombreVia,
            request.NumeroVia,
            request.Piso,
            request.NumeroDpto,
            request.Manzana,
            request.Lote,
            request.IdUbigeo,
            request.Referencia,
            request.Latitud,
            request.Longitud,
            request.Estado,
            request.UsuarioModificacion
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

        string parametros = StoredProcedureUtil.FormatParameters(request.IdDireccion, request.UsuarioModificacion);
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

    public async Task<OperationResult> UpdateAddressFiscalAsync(AddressFiscal request)
    {
        ArgumentNullException.ThrowIfNull(request);

        string parametros = StoredProcedureUtil.FormatParameters(request.IdDireccion, request.Fiscal, request.UsuarioModificacion);
        object parameters = new { parametros, indice = Indexes.Index40 };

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