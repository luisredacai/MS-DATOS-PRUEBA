using Domain.Common;
using Domain.Entities;
using Domain.RepositoriesInterfaces;
using Infrastructure.Exceptions;
using Infrastructure.Persistence;
using Infrastructure.Utils;
using System;
using static Infrastructure.Utils.StoredProcedureNames;

namespace Infrastructure.Repositories;

public sealed class PhoneRepository : IPhoneRepository
{
    private readonly IDapperWrapper dapperWrapper;

    public PhoneRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
    }

    public async Task<(IEnumerable<PhoneList> phones, int totalRecords)> GetPhonesByContactIdAsync(PhoneByContactFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        string parametros = StoredProcedureUtil.FormatParameters(filter.idContacto, filter.page, filter.pageSize);
        object parameters = new { parametros, indice = Indexes.IndexNull };

        try
        {
            (IEnumerable<PhoneList> phones, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<PhoneList, int>(PhoneStore.SpPhoneByContactId, parameters);

            return (phones ?? Enumerable.Empty<PhoneList>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetPhones, ex);
        }
    }

    public async Task<OperationResult> CreatePhoneAsync(PhoneCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrEmpty(request.numeroTelefono);

        string parametros = StoredProcedureUtil.FormatParameters(
            request.numeroTelefono,
            request.idTipoTelefono,
            request.estado,
            request.usuarioCreacion,
            request.idContacto
        );
        
        object parameters = new { parametros, indice = Indexes.Index50 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ContactStore.SpContact, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.CreatePhone, ex);
        }
    }

    public async Task<OperationResult> DeletePhoneAsync(PhoneDelete request)
    {
        ArgumentNullException.ThrowIfNull(request);

        string parametros = StoredProcedureUtil.FormatParameters(request.idTelefono, request.usuarioModificacion);
        object parameters = new { parametros, indice = Indexes.Index60 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ContactStore.SpContact, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.DeletePhone, ex);
        }
    }
}