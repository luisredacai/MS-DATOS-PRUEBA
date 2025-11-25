using infrastructure.Exceptions;
using System;
using static infrastructure.Utils.StoredProcedureNames;
using domain.Entities;
using domain.RepositoriesInterfaces;
using domain.Common;
using infrastructure.Persistence;
using infrastructure.Utils;

namespace infrastructure.Repositories;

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

        string parametros = StoredProcedureUtil.FormatParameters(filter.IdContacto, filter.Page, filter.PageSize);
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
        ArgumentException.ThrowIfNullOrEmpty(request.NumeroTelefono);

        string parametros = StoredProcedureUtil.FormatParameters(
            request.NumeroTelefono,
            request.IdTipoTelefono,
            request.Estado,
            request.UsuarioCreacion,
            request.IdContacto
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

        string parametros = StoredProcedureUtil.FormatParameters(request.IdTelefono, request.UsuarioModificacion);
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