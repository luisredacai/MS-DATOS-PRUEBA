using Dapper;
using domain.Common;
using domain.Entities;
using domain.RepositoriesInterfaces;
using infrastructure.Exceptions;
using infrastructure.Persistence;
using infrastructure.Persistence.Helpers;
using infrastructure.Utils;
using Microsoft.VisualBasic;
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

    public async Task<OperationResult> UpdateClientIntranetAsync(ClientIntranetUpdate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            object parameters = new
            {
                _cod_cli = request.CodigoCliente,
                _id_client_cp = request.IdClientCp,
                _raz_soc = request.RazonSocial,
                _nom_com = request.NombreComercial,
                _descripcion = request.Observacion,
                _sector = request.CodigoSector,
                _territorio = request.CodigoTerritorio,
                _tipo_cliente = request.TipoCliente,
                _rubro = request.Rubro,
                _nro_doc = request.NumeroDocumento,
                _user = request.Usuario,
                _usu_intra = request.UsuarioIntranet,
                _web = request.SitioWeb,
                _aniversario = DbTypeMapper.PrepareValue(DateOnly.ParseExact(request.FechaAniversario, "yyyyMMdd", null)),
                _iddepartamento = request.IdDepartamento
            };

            FunctionCallParameters parameterss = DbParameters.FnFromModel(parameters);
            await dapperWrapper.QueryFunctionAsync<int>(
                ClientIntranetStore.FnActualizarMantenerCliente,
                parameterss
            );

            return new OperationResult { CodResultado = 0, DesResultado = ConstantHelpers.Success };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GuardarClientIntranet, ex);
        }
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
