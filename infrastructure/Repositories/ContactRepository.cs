using domain.Common;
using domain.Entities;
using domain.RepositoriesInterfaces;
using infrastructure.Persistence;
using infrastructure.Utils;
using infrastructure.Exceptions;
using static infrastructure.Utils.StoredProcedureNames;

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
            filter.idCliente,
            filter.page,
            filter.pageSize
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

        string parametros = StoredProcedureUtil.FormatParameters(filter.idContacto, filter.page, filter.pageSize);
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
        ArgumentException.ThrowIfNullOrEmpty(request.primerNombre);

        string parametros = StoredProcedureUtil.FormatParameters(
            request.idTipoContacto,
            request.idTipoCargo,
            request.idTipoDocumento,
            request.numeroDocumento,
            request.primerNombre,
            request.segundoNombre,
            request.apellidoPaterno,
            request.apellidoMaterno,
            request.fechaNacimiento.ToString("yyyy-MM-dd"),
            request.esAutorizado,
            request.usuarioCreacion,
            request.idCliente,
            request.estado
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
        ArgumentException.ThrowIfNullOrEmpty(request.primerNombre);

        string parametros = StoredProcedureUtil.FormatParameters(
            request.idContacto,
            request.idTipoContacto,
            request.idTipoCargo,
            request.idTipoDocumento,
            request.numeroDocumento,
            request.primerNombre,
            request.segundoNombre,
            request.apellidoPaterno,
            request.apellidoMaterno,
            request.fechaNacimiento.ToString("yyyy-MM-dd"),
            request.esAutorizado,
            request.usuarioModificacion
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

        string parametros = StoredProcedureUtil.FormatParameters(request.idContacto, request.usuarioModificacion);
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
            request.idContacto,
            request.esAutorizado,
            request.usuarioModificacion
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