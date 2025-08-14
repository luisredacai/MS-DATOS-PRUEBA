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

public sealed class PhoneRepository : IPhoneRepository
{
    private const string StoredProcedureName = "usp_contacto";
    private const int GetPhonesIndex = 60;
    private const int CreatePhoneIndex = 70;
    private const int DeletePhoneIndex = 80;

    private readonly IDapperWrapper dapperWrapper;

    public PhoneRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
    }

    public async Task<(List<PhoneList> phones, int totalRecords)> GetPhonesByContactAsync(PhoneByContactFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);

        var parametros = StoredProcedureUtil.FormatParameters(filter.idContacto, filter.page, filter.pageSize);
        var parameters = new { parametros, indice = GetPhonesIndex };

        try
        {
            (IEnumerable<PhoneList> phones, IEnumerable<int> countResult) =
                await dapperWrapper.QueryMultipleAsync<PhoneList, int>(StoredProcedureName, parameters);

            return (phones?.ToList() ?? new List<PhoneList>(), countResult?.FirstOrDefault() ?? 0);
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

        var parametros = StoredProcedureUtil.FormatParameters(
            request.numeroTelefono,
            request.idTipoTelefono,
            request.estado,
            request.usuarioCreacion,
            request.idContacto
        );
        
        var parameters = new { parametros, indice = CreatePhoneIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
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

        var parametros = StoredProcedureUtil.FormatParameters(request.idTelefono, request.usuarioModificacion);
        var parameters = new { parametros, indice = DeletePhoneIndex };

        try
        {
            var result = await dapperWrapper.QueryAsync<OperationResult>(StoredProcedureName, parameters);
            return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.DeletePhone, ex);
        }
    }
}