
using domain.Common;
using domain.Entities;
using domain.RepositoriesInterfaces;
using infrastructure.Exceptions;
using infrastructure.Persistence;
using infrastructure.Persistence.Helpers;
using infrastructure.Utils;
using static infrastructure.Utils.StoredProcedureNames;

namespace infrastructure.Repositories;
public  class ClientIntranetRepository:IClientIntranetRepository
{
    private readonly IPostgresWrapper dapperWrapper;
    private readonly IDapperWrapper dapperWrappersqlserver;
    public ClientIntranetRepository(IPostgresWrapper postgresWrapper, IMongoWrapper mongoWrapper, IDapperWrapper dapperWrappersqlserver)
    {
        ArgumentNullException.ThrowIfNull(postgresWrapper);
        ArgumentNullException.ThrowIfNull(mongoWrapper);
        ArgumentNullException.ThrowIfNull(dapperWrappersqlserver);
        this.dapperWrapper = postgresWrapper;
        this.dapperWrappersqlserver = dapperWrappersqlserver;
    }

    public async Task<ClientCrmGetRespuesta> GetClientIntranetAsync(ClientConsult request)
    {
        ArgumentNullException.ThrowIfNull(request);

        object parameters = new
        {
            CLII_COD_CLIENTE = request.CodCliente
        };

        IEnumerable<ClientCrmGetRespuesta> result = await dapperWrappersqlserver.QueryAsync<ClientCrmGetRespuesta>(
            ClientIntranetStore.FnGetCliente,
            parameters
        );

        ClientCrmGetRespuesta? entity = result.FirstOrDefault();
        if (entity is null)
        {
            throw new InvalidOperationException(OperationMessages.RepositoryErrors.GetCorreoContacto);
        }

        return entity;
    }

    public async Task<DireccionGetRespuesta> GetDireccionIntranetAsync(DireccionConsult request)
    {
        ArgumentNullException.ThrowIfNull(request);

        object parameters = new
        {
            RCDI_COD_DIRECCION = request.CodDireccion
        };

        IEnumerable<DireccionGetRespuesta> result = await dapperWrappersqlserver.QueryAsync<DireccionGetRespuesta>(
            ClientIntranetStore.FnGetDireccion,
            parameters
        );

        DireccionGetRespuesta? entity = result.FirstOrDefault();
        if (entity is null)
        {
            throw new InvalidOperationException(OperationMessages.RepositoryErrors.GetCorreoContacto);
        }

        return entity;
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
            IReadOnlyList<int> resultadoLista = await dapperWrapper.QueryFunctionAsync<int>(
                ClientIntranetStore.FnActualizarMantenerCliente,
                parameterss
            );

            int resultado = resultadoLista.FirstOrDefault();

            return new OperationResult { CodResultado = resultado, DesResultado = ConstantHelpers.Success };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateClientIntranet, ex);
        }
    }


    public async Task<OperationResult> KeepAddressIntranetAsync(KeepAddressUpdate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            object parameters = new
            {
                _cod_dir = request.CodDireccion,
                _cod_dir_crm = request.CodDireccionCrm,
                _cod_cli = request.CodCliente,
                _direccion = request.Direccion,
                _referencia = request.Referencia,
                _ubigeo = request.Ubigeo,
                _latitud = request.Latitud,
                _longitud = request.Longitud,
                _tipo_via = request.TipoVia,
                _nombre_via = request.NombreVia,
                _tipo_nro = request.TipoNumero,
                _desc_nro = request.DescripcionNumero,
                _fiscal = request.Fiscal
            };

            FunctionCallParameters parameterss = DbParameters.FnFromModel(parameters);

            IReadOnlyList<int> resultadoLista = await dapperWrapper.QueryFunctionAsync<int>(
                ClientIntranetStore.FnActualizarMantenerDireccion,
                parameterss
            );

            int resultado = resultadoLista.FirstOrDefault();

            return new OperationResult
            {
                CodResultado = resultado,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(
                OperationMessages.RepositoryErrors.UpdateClientIntranet,
                ex
            );
        }
    }

    public async Task<OperationResult> KeepContactIntranetAsync(KeepContactCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            object parameters = new
            {
                _cli_codigo = request.CliCodigo,
                _cont_codigo = request.ContCodigo,
                _cod_intra_cont = request.CodIntraContacto,
                _cont_nombre = request.Nombre,
                _cont_apellidos = request.Apellidos,
                _cont_telefono1 = request.Telefono1,
                _cont_telefono2 = request.Telefono2,
                _cont_celular = request.Celular,
                _cont_email = request.Email,
                _cont_observacion = request.Observacion,
                _cont_tipo = request.Tipo,
                _cont_inactivo = request.Inactivo,
                _cont_cargo = request.Cargo,
                _cont_trato = request.Trato,
                _cont_envio_email = request.EnvioEmail,
                _cont_usrreg = request.UsuarioRegistro,
                _estcontacto = request.EstadoContacto
            };

            FunctionCallParameters parameterss = DbParameters.FnFromModel(parameters);

            IReadOnlyList<int> resultadoLista = await dapperWrapper.QueryFunctionAsync<int>(
                ClientIntranetStore.FnActualizarMantenerContacto,
                parameterss
            );

            int resultado = resultadoLista.FirstOrDefault();

            return new OperationResult
            {
                CodResultado = resultado,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(
                OperationMessages.RepositoryErrors.UpdateClientIntranet,
                ex
            );
        }
    }


    public async Task<OperationResult>GuardarClientIntranetAsync(ClientIntranetGuardar request)
    {
        ArgumentNullException.ThrowIfNull(request); 

        try
        {
            object parameters = new
            {
                _cliente_id = request.ClienteId,
                _comercial_str = request.Comercial,
                _postventa_str = request.Postventa,
                _bool_comercial_ = request.Bcomercial,
                _bool_postventa_ = request.Bpostventa
            };

            FunctionCallParameters parameterss = DbParameters.FnFromModel(parameters);

            await dapperWrapper.QueryFunctionAsync<object>(
               ClientIntranetStore.FnActualizarComercialPostventaCliente,
               parameterss
           );

            return new OperationResult
            {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GuardarClientIntranet, ex);
        }
    }

    public async Task<OperationResult> InsertProductIntranetAsync(ProductInsert request)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            object parameters = new
            {
                _tab_descripcion = request.Descripcion,
                _tab_descripcion_breve = request.DescripcionBreve
            };

            FunctionCallParameters parameterss = DbParameters.FnFromModel(parameters);

            IReadOnlyList<int> resultadoLista = await dapperWrapper.QueryFunctionAsync<int>(
               ClientIntranetStore.FnInsertarProductoCrm,
               parameterss
           );

            int resultado = resultadoLista.FirstOrDefault();

            return new OperationResult
            {
                CodResultado = resultado,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GuardarClientIntranet, ex);
        }
    }
}