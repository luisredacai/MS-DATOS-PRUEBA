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

public sealed class EmailRepository : IEmailRepository
{
    private const string StoredProcedureName = "usp_contacto";
    private const int GetEmailsIndex = 90;
    private const int CreateEmailIndex = 100;
    private const int DeleteEmailIndex = 110;

    private readonly IDapperWrapper dapperWrapper;

    public EmailRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
    }

    public async Task<(List<EmailList> emails, int totalRecords)> GetEmailsByContactAsync(EmailByContactFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var parametros = StoredProcedureUtil.FormatParameters(filter.idContacto, filter.page, filter.pageSize);
        var parameters = new { parametros, indice = GetEmailsIndex };

        try
        {
            (IEnumerable<EmailList> emails, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<EmailList, int>(StoredProcedureName, parameters);

            return (emails?.ToList() ?? new List<EmailList>(), countResult?.FirstOrDefault() ?? 0);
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

        var parametros = StoredProcedureUtil.FormatParameters(
            request.direccionCorreo,
            request.idTipoCorreo,
            request.estado,
            request.usuarioCreacion,
            request.idContacto
        );

        var parameters = new { parametros, indice = CreateEmailIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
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

        var parametros = StoredProcedureUtil.FormatParameters(request.idCorreo, request.usuarioModificacion);
        var parameters = new { parametros, indice = DeleteEmailIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.DeleteEmail, ex);
        }
    }
}