using domain.Common;
using domain.Entities;
using domain.RepositoriesInterfaces;
using infrastructure.Exceptions;
using infrastructure.Persistence;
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

        this.dapperWrapper = dapperWrapper;
    }

    public Task<OperationResult> CreateClientIntranetAsync(ClientCrmCreate request)
    {
        throw new NotImplementedException();
    }
    //public async Task<OperationResult> CreateClientCrmAsync(ClientCrmCreate request)
    //{
    //    //ArgumentNullException.ThrowIfNull(request);
    //    //ClientCrmSpParameters parameters = ClientCrmSpParameters.FromRequest(request);

    //    //string outputCliiCodCliente = ClientCrmSpParameters.CLII_COD_CLIENTE;

    //    //try
    //    //{
    //    //    int newClientId = await dapperWrapper.QueryAsync<ClientCrmSpParameters, int>(
    //    //        ClientCrmStore.SpCreaClienteCrm,
    //    //        parameters,
    //    //        p => p.Add(outputCliiCodCliente, dbType: DbType.Int32, direction: ParameterDirection.Output),
    //    //        outputCliiCodCliente
    //    //    );

    //    //    if (newClientId > 0)
    //    //    {
    //    //        return new OperationResult
    //    //        {
    //    //            CodResultado = newClientId,
    //    //            DesResultado = $"Cliente creado exitosamente. ID: {newClientId}"
    //    //        };
    //    //    }

    //    //    return new OperationResult
    //    //    {
    //    //        CodResultado = 0,
    //    //        DesResultado = "Fallo: No se generó un ID de cliente."
    //    //    };
    //    }
    //    catch (Exception ex)
    //    {
    //        throw new RepositoryException(OperationMessages.RepositoryErrors.CreateClientCrm, ex);
    //    }
    //}


}
