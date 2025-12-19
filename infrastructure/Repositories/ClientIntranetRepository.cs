using Dapper;
using domain.Common;
using domain.Entities;
using domain.RepositoriesInterfaces;
using infrastructure.Exceptions;
using infrastructure.Persistence;
using infrastructure.Persistence.Helpers;
using infrastructure.Utils;
using System.Data;
using static infrastructure.Utils.StoredProcedureNames;

namespace infrastructure.Repositories;
public  class ClientIntranetRepository:IClientIntranetRepository
{
    private readonly IPostgresWrapper dapperWrapper;
    public ClientIntranetRepository(IPostgresWrapper postgresWrapper, IMongoWrapper mongoWrapper)
    {
        ArgumentNullException.ThrowIfNull(postgresWrapper);
        ArgumentNullException.ThrowIfNull(mongoWrapper);

        this.dapperWrapper = postgresWrapper;
    }

    public Task<OperationResult> CreateClientIntranetAsync(ClientCrmCreate request)
    {
        throw new NotImplementedException();
    }
    public async Task<OperationResult>GuardarClientIntranetAsync(ClientIntranetGuardar request)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            var parameters = DbParameters.Fn(
                new FnArg("_cliente_id", request.ClienteId),
                new FnArg("_comercial_str", request.Comercial),
                new FnArg("_postventa_str", request.Postventa),
                new FnArg("_bool_comercial_", request.Bcomercial),
                new FnArg("_bool_postventa_", request.Bpostventa)
            );

            await dapperWrapper.QueryFunctionAsync<OperationResult>(
               ClientIntranetStore.FnActualizarComercialPostventaCliente,
               parameters
           );

            return new OperationResult { CodResultado = 0, DesResultado = ConstantHelpers.Success };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GuardarClientIntranet, ex);
        }
    }
}
