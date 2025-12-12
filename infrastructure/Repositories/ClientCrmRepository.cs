using Dapper;
using domain.Common;
using domain.Entities;
using domain.RepositoriesInterfaces;
using infrastructure.Exceptions;
using infrastructure.Persistence;
using infrastructure.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static infrastructure.Utils.StoredProcedureNames;

namespace infrastructure.Repositories;
public  class ClientCrmRepository:IClientCrmRepository
{
    private readonly IDapperWrapper dapperWrapper;
    public ClientCrmRepository(IDapperWrapper dapperWrapper, IMongoWrapper mongoWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
        if (mongoWrapper == null) throw new ArgumentNullException(nameof(mongoWrapper));
    }
    public async Task<OperationResult> CreateClientCrmAsync(ClientCrmCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpParameters parameters = ClientCrmSpParameters.FromRequest(request);

        const string outputCliiCodCliente = ClientCrmSpParameters.CLII_COD_CLIENTE;

        try
        {
            int newClientId = await dapperWrapper.ExecuteWithOutputAndInputAsync<ClientCrmSpParameters, int>(
                ClientCrmStore.SpCreaClienteCrm,
                parameters,
                p => p.Add(outputCliiCodCliente, dbType: DbType.Int32, direction: ParameterDirection.Output),
                outputCliiCodCliente
            );

            if (newClientId > 0)
            {
                return new OperationResult()
                {
                    CodResultado = newClientId,
                    DesResultado = $"Cliente creado exitosamente. ID: {newClientId}"
                };
            }

            return new OperationResult() { CodResultado = 0, DesResultado = "Fallo: No se generó un ID de cliente." };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }

    public async Task<OperationResult> CreateClientCorreoCrmAsync(ClientCorreoCrmCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        object parameters = new
        {
            RCOI_COD_CORREO = request.CodigoCorreo,
            RCOI_COD_CLIENTE = request.CodigoCliente,
            CORV_DIRECCION_CORREO = request.DireccionCorreo,
            RCOV_TIPO_CORREO = request.TipoCorreo,
            RCOB_PRINCIPAL = request.EsPrincipal,
            CORI_EST_REGISTRO = request.EstadoRegistro,
            CORV_USUARIO_CREACION = request.UsuarioCreacion,
            CORD_FECHA_CREACION = request.FechaCreacion,
            CORV_USUARIO_ACTUALIZACION = request.UsuarioActualizacion,
            CORD_FECHA_ACTUALIZACION = request.FechaActualizacion
        };

        try
        {
             await dapperWrapper.QueryAsync<OperationResult>(
                ClientCrmStore.SpCreaCorreoClienteCrm,
                parameters
            );

            return new OperationResult() { CodResultado = 0, DesResultado = "Exito" };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }

    public async Task<OperationResult> CreateClientPhoneCrmAsync(ClientPhoneCrmCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        object parameters = new
        {
            RCTI_COD_TELEFONO = request.CodigoTelefono,
            RCTI_COD_CLIENTE = request.CodigoCliente,
            TELV_NUMERO_TELEFONO = request.NumeroTelefono,
            RCTB_PRINCIPAL = request.EsPrincipal,
            TELV_NUMERO_ANEXO = request.NumeroAnexo,
            TELI_COD_TIPO_TELEFONO = request.CodigoTipoTelefono,
            TELI_COD_TIPO_OPERADOR = request.CodigoTipoOperador,
            TELI_EST_REGISTRO = request.EstadoRegistro,
            TELV_USUARIO_CREACION = request.UsuarioCreacion,
            TELD_FECHA_CREACION = request.FechaCreacion,
            TELV_USUARIO_ACTUALIZACION = request.UsuarioActualizacion,
            TELD_FECHA_ACTUALIZACION = request.FechaActualizacion
        };

        try
        {
            await dapperWrapper.QueryAsync<OperationResult>(
               ClientCrmStore.SpCreaTelefonoClienteCrm,
               parameters
           );

            return new OperationResult() { CodResultado = 0, DesResultado = "Exito" };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }
}