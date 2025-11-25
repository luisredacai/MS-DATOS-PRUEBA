using infrastructure.Exceptions;
using static infrastructure.Utils.StoredProcedureNames;
using domain.Entities;
using domain.RepositoriesInterfaces;
using domain.Common;
using infrastructure.Persistence;
using infrastructure.Utils;

namespace infrastructure.Repositories;

public sealed class ContactRepository : IContactRepository
{
    private readonly IDapperWrapper dapperWrapper;

    public ContactRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
    }

    public async Task<(IEnumerable<ContactList> contacts, int totalRecords)> GetContactsByClientIdAsync(ContactFilter filter)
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
            (IEnumerable<ContactList> contacts, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<ContactList, int>(ContactStore.SpContactByClientId, parameters);

            return (contacts ?? Enumerable.Empty<ContactList>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetContacts, ex);
        }
    }

    public async Task<(IEnumerable<ContactByIdList> contacts, int totalRecords)> GetContactsByIdAsync(ContactByIdFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        string parametros = StoredProcedureUtil.FormatParameters(filter.IdContacto);
        object parameters = new { parametros, indice = Indexes.IndexNull };

        try
        {
            (IEnumerable<ContactByIdList> contacts, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<ContactByIdList, int>(ContactStore.SpContactById, parameters);

            return (contacts ?? Enumerable.Empty<ContactByIdList>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetContacts, ex);
        }
    }

    public async Task<OperationResult> CreateContactAsync(ContactCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrEmpty(request.PrimerNombre);

        string parametros = StoredProcedureUtil.FormatParameters(
            request.IdTipoContacto,
            request.IdTipoCargo,
            request.IdTipoDocumento,
            request.NumeroDocumento,
            request.PrimerNombre,
            request.SegundoNombre,
            request.ApellidoPaterno,
            request.ApellidoMaterno,
            request.FechaNacimiento.ToString("yyyy-MM-dd"),
            request.EsAutorizado,
            request.UsuarioCreacion,
            request.IdCliente,
            request.Estado
        );

        object parameters = new { parametros, indice = Indexes.Index10 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ContactStore.SpContact, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.CreateContact, ex);
        }
    }

    public async Task<OperationResult> UpdateContactAsync(ContactUpdate request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrEmpty(request.PrimerNombre);

        string parametros = StoredProcedureUtil.FormatParameters(
            request.IdContacto,
            request.IdTipoContacto,
            request.IdTipoCargo,
            request.IdTipoDocumento,
            request.NumeroDocumento,
            request.PrimerNombre,
            request.SegundoNombre,
            request.ApellidoPaterno,
            request.ApellidoMaterno,
            request.FechaNacimiento.ToString("yyyy-MM-dd"),
            request.EsAutorizado,
            request.UsuarioModificacion
        );

        object parameters = new { parametros, indice = Indexes.Index20 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ContactStore.SpContact, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateContact, ex);
        }
    }

    public async Task<OperationResult> DeleteContactAsync(ContactDelete request)
    {
        ArgumentNullException.ThrowIfNull(request);

        string parametros = StoredProcedureUtil.FormatParameters(request.IdContacto, request.UsuarioModificacion);
        object parameters = new { parametros, indice = Indexes.Index30 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ContactStore.SpContact, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.DeleteContact, ex);
        }
    }

    public async Task<OperationResult> UpdateContactAuthorizedAsync(ContactAuthorized request)
    {
        ArgumentNullException.ThrowIfNull(request);

        string parametros = StoredProcedureUtil.FormatParameters(
            request.IdContacto,
            request.EsAutorizado,
            request.UsuarioModificacion
        );

        object parameters = new { parametros, indice = Indexes.Index40 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ContactStore.SpContact, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateContactAuthorized, ex);
        }
    }
}