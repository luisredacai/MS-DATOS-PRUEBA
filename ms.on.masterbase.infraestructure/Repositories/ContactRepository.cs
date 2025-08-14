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

public sealed class ContactRepository : IContactRepository
{
    private const string StoredProcedureName = "usp_contacto";
    private const int GetContactsIndex = 10;
    private const int GetContactByIdIndex = 20;
    private const int CreateContactIndex = 30;
    private const int UpdateContactIndex = 40;
    private const int DeleteContactIndex = 50;
    private const int UpdateContactAuthorizedIndex = 120;

    private readonly IDapperWrapper dapperWrapper;

    public ContactRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
    }

    public async Task<(List<ContactList> contacts, int totalRecords)> GetContactsListAsync(ContactFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var parametros = StoredProcedureUtil.FormatParameters(filter.numeroDocumento, filter.page, filter.pageSize);
        var parameters = new { parametros, indice = GetContactsIndex };

        try
        {
            (IEnumerable<ContactList> contacts, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<ContactList, int>(StoredProcedureName, parameters);

            return (contacts?.ToList() ?? new List<ContactList>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetContacts, ex);
        }
    }

    public async Task<(List<ContactByIdList> contacts, int totalRecords)> GetContactsByIdAsync(ContactByIdFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var parametros = StoredProcedureUtil.FormatParameters(filter.idContacto, filter.page, filter.pageSize);
        var parameters = new { parametros, indice = GetContactByIdIndex };

        try
        {
            (IEnumerable<ContactByIdList> contacts, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<ContactByIdList, int>(StoredProcedureName, parameters);

            return (contacts?.ToList() ?? new List<ContactByIdList>(), countResult?.FirstOrDefault() ?? 0);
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

        var parametros = StoredProcedureUtil.FormatParameters(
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

        var parameters = new { parametros, indice = CreateContactIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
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

        var parametros = StoredProcedureUtil.FormatParameters(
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

        var parameters = new { parametros, indice = UpdateContactIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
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

        var parametros = StoredProcedureUtil.FormatParameters(request.idContacto, request.usuarioModificacion);
        var parameters = new { parametros, indice = DeleteContactIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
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

        var parametros = StoredProcedureUtil.FormatParameters(
            request.idContacto,
            request.esAutorizado,
            request.usuarioModificacion
        );

        var parameters = new { parametros, indice = UpdateContactAuthorizedIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateContactAuthorized, ex);
        }
    }
}