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

    public async Task<OperationResult> CreateClientMeetingCrmAsync(ClientMeetingCrmCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientMeetingSpParameters parameters = ClientMeetingSpParameters.FromRequest(request);

        const string outputCodReunion = ClientMeetingSpParameters.COD_REUNION;

        try
        {
            int newCodReunion = await dapperWrapper.ExecuteWithOutputAndInputAsync<ClientMeetingSpParameters, int>(
                ClientCrmStore.SpCreaMeetingClienteCrm,
                parameters,
                p => p.Add(outputCodReunion, dbType: DbType.Int32, direction: ParameterDirection.Output),
                outputCodReunion
            );

            if (newCodReunion > 0)
            {
                return new OperationResult()
                {
                    CodResultado = newCodReunion,
                    DesResultado = $"Cliente reunion creado exitosamente. ID: {newCodReunion}"
                };
            }

            return new OperationResult() { CodResultado = 0, DesResultado = "Fallo: No se generó un ID de Cliente reunion." };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }
    public async Task<OperationResult> UpdateClientCrmAsync(ClientCrmUpdate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        object parameters = new
        {
            CLII_COD_CLIENTE = request.CodigoCliente,
            CLIV_RAZON_SOCIAL = request.RazonSocial,
            CLIV_NOMBRE_COMERCIAL = request.NombreComercial,
            CLII_COD_TIPO_DOCUMENTO = request.CodigoTipoDocumento,
            CLIV_NUMERO_DOCUMENTO = request.NumeroDocumento,
            CLIV_SIGLAS = request.Siglas,
            CLID_ANIVERSARIO = request.Aniversario,
            CLIV_SITIO_WEB = request.SitioWeb,
            CLIV_OBSERVACION = request.Observacion,
            CLII_COD_TIPO_SECTOR = request.CodigoTipoSector,
            CLII_COD_TERRITORIO = request.CodigoTerritorio,
            CLII_COD_TIPO_CLIENTE = request.CodigoTipoCliente,
            CLII_COD_TIPO_RUBRO = request.CodigoTipoRubro,
            CLII_COD_TIPO_CATEGORIA = request.CodigoTipoCategoria,
            CLII_COD_TIPO_ESTADO_CLIENTE = request.CodigoTipoEstadoCliente,
            CLIB_EXCEPCION = request.Excepcion,
            CLII_COD_CLIENTE_PADRE = request.CodigoClientePadre,
            CLIB_CATEGORIA_AUTOMATICA = request.CategoriaAutomatica,
            CLIB_ES_PROVINCIA = request.EsProvincia,
            CLII_CODIGO_CC = request.CodigoCC,
            CLII_CODIGO_CP = request.CodigoCP,
            CLII_EST_REGISTRO = request.EstadoRegistro,
            CLIV_USUARIO_CREACION = request.UsuarioCreacion,
            CLID_FECHA_CREACION = request.FechaCreacion,
            CLIV_USUARIO_ACTUALIZACION = request.UsuarioActualizacion,
            CLID_FECHA_ACTUALIZACION = request.FechaActualizacion,
            CLII_NRO_TRABAJADORES = request.NroTrabajadores,
            CLII_NRO_SEDES = request.NroSedes,
            CLII_COD_CLIENTEORIGEN = request.CodigoClienteOrigen,
            CLII_COD_CLIENTECANAL = request.CodigoClienteCanal
        };

        try
        {
            await dapperWrapper.QueryAsync<OperationResult>(
              ClientCrmStore.SpActualizaClienteCrm,
              parameters
          );

            return new OperationResult() { CodResultado = 0, DesResultado = "Exito" };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateFactibility, ex);
        }
    }

    public async Task<OperationResult> UpdateClientMeetingCrmAsync(ClientMeetingCrmUpdate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        object parameters = new
        {
            REUI_COD_REUNION = request.CodigoReunion,
            REUV_ASUNTO = request.Asunto,
            REUV_DESCRIPCION = request.Descripcion,
            REUI_COD_TIPO_ESTADO = request.CodigoTipoEstado,
            REUI_COD_TIPO_REUNION = request.CodigoTipoReunion,
            REUD_FECHA_INICIO = request.FechaInicio,
            REUD_FECHA_FIN = request.FechaFin,
            REUI_DURACION_HORAS = request.DuracionHoras,
            REUI_DURACION_MINUTOS = request.DuracionMinutos,
            REUI_IDCONTACTO_ACTIVIDAD = request.IdContactoActividad,
            REUI_COD_TIPO_REPETIR_FRECUENCIA = request.CodigoTipoRepetirFrecuencia,
            REUI_COD_TIPO_HORA_ALERTA_EMERGENTE = request.CodigoTipoHoraAlertaEmergente,
            REUI_COD_TIPO_HORA_ALERTA_CORREO = request.CodigoTipoHoraAlertaCorreo,
            REUI_EST_REGISTRO = request.EstadoRegistro,
            REUV_USUARIO_CREACION = request.UsuarioCreacion,
            REUD_FECHA_CREACION = request.FechaCreacion,
            REUV_USUARIO_ACTUALIZACION = request.UsuarioActualizacion,
            REUD_FECHA_ACTUALIZACION = request.FechaActualizacion,
            cod_motivo_eliminacion = request.CodigoMotivoEliminacion,
            desc_motivo_eliminacion = request.DescripcionMotivoEliminacion
        };

        try
        {
            await dapperWrapper.QueryAsync<OperationResult>(
              ClientCrmStore.SpActualizaClienteMeetingCrm,
              parameters
          );

            return new OperationResult() { CodResultado = 0, DesResultado = "Exito" };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateFactibility, ex);
        }
    }

}