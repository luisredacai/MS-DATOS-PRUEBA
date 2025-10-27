using Domain.Common;
using Domain.Entities;
using Domain.RepositoriesInterfaces;
using Infrastructure.Exceptions;
using Infrastructure.Persistence;
using Infrastructure.Utils;
using System;
using static Infrastructure.Utils.StoredProcedureNames;

namespace Infrastructure.Repositories;

public sealed class EmailRepository : IEmailRepository
{
    private readonly IDapperWrapper dapperWrapper;

    public EmailRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
    }

    public async Task<(IEnumerable<EmailList> emails, int totalRecords)> GetEmailsByContactIdAsync(EmailByContactFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        string parametros = StoredProcedureUtil.FormatParameters(filter.idContacto, filter.page, filter.pageSize);
        object parameters = new { parametros, indice = Indexes.IndexNull };

        try
        {
            (IEnumerable<EmailList> emails, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<EmailList, int>(EmailStore.SpEmailByContactId, parameters);

            return (emails ?? Enumerable.Empty<EmailList>(), countResult?.FirstOrDefault() ?? 0);
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GetEmails, ex);
        }
    }

    public async Task<OperationResult> CreateEmailAsync(EmailCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrEmpty(request.direccionCorreo);

        string parametros = StoredProcedureUtil.FormatParameters(
            request.direccionCorreo,
            request.idTipoCorreo,
            request.estado,
            request.usuarioCreacion,
            request.idContacto
        );

        object parameters = new { parametros, indice = Indexes.Index70 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ContactStore.SpContact, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.CreateEmail, ex);
        }
    }

    public async Task<OperationResult> DeleteEmailAsync(EmailDelete request)
    {
        ArgumentNullException.ThrowIfNull(request);

        string parametros = StoredProcedureUtil.FormatParameters(request.idCorreo, request.usuarioModificacion);
        object parameters = new { parametros, indice = Indexes.Index80 };

        try
        {
            IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ContactStore.SpContact, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.DeleteEmail, ex);
        }
    }
}