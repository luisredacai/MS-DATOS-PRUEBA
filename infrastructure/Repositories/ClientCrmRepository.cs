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

        object parameters = new
        {
            RORI_COD_CLIENTE = request.CodigoCliente,
            REUV_ASUNTO = request.Asunto,
            REUV_DESCRIPCION = request.Descripcion,
            REUD_FECHA_INICIO = request.FechaInicio,
            REUD_FECHA_FIN = request.FechaFin,
            REUI_DURACION_HORAS = request.DuracionHoras,
            REUI_DURACION_MINUTOS = request.DuracionMinutos,
            REUV_REPETIR_DIAS_SEMANA = request.RepetirDiasSemana,
            REUI_COD_TIPO_ESTADO = request.CodigoTipoEstado,
            REUI_COD_TIPO_REUNION = request.CodigoTipoReunion,
            REUI_COD_TIPO_REPETIR_FRECUENCIA = request.CodigoTipoRepetirFrecuencia,
            REUI_REPETIR_INTERVALO = request.RepetirIntervalo,
            REUI_COD_TIPO_REPETIR = request.CodigoTipoRepetir,
            REUD_REPETIR_FECHA_HASTA = request.RepetirFechaHasta,
            REUI_REPETIR_CANTIDAD = request.RepetirCantidad,
            REUI_COD_TIPO_HORA_ALERTA_EMERGENTE = request.CodigoTipoHoraAlertaEmergente,
            REUI_COD_TIPO_HORA_ALERTA_CORREO = request.CodigoTipoHoraAlertaCorreo,
            REUI_COD_REUNION_PADRE = request.CodigoReunionPadre,
            REUI_EST_REGISTRO = request.EstadoRegistro,
            REUV_USUARIO_CREACION = request.UsuarioCreacion,
            REUD_FECHA_CREACION = request.FechaCreacion,
            REUV_USUARIO_ACTUALIZACION = request.UsuarioActualizacion,
            REUD_FECHA_ACTUALIZACION = request.FechaActualizacion,
            REUI_IDCONTACTO_ACTIVIDAD = request.IdContactoActividad,
            direccionId = request.DireccionId,
            flg_asignacion_reunion = request.FlgAsignacionReunion,
            cod_motivo_eliminacion = request.CodigoMotivoEliminacion,
            desc_motivo_eliminacion = request.DescripcionMotivoEliminacion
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

    //public async Task<OperationResult> GuardarClientePorUsuarioCrmAsync(ClientCrmGuardarClientePorUsuario request)
    //{
    //    ArgumentNullException.ThrowIfNull(request);
    //    ClientCrmSpGuardarClienteUsuario parameters = ClientCrmSpGuardarClienteUsuario.FromRequest(request);

    //    const string outputDesMensajeImportado = ClientCrmSpGuardarClienteUsuario.DES_MENSAJE_IMPORTADO;
    //    const string outputCodRespuestaImportado = ClientCrmSpGuardarClienteUsuario.COD_RESPUESTA_IMPORTADO;

    //    try
    //    {
    //        int guardarClientePorUsuario = await dapperWrapper.ExecuteWithOutputAndInputAsync<ClientCrmSpGuardarClienteUsuario, int>(
    //            ClientCrmStore.SpGuardarClientePorUsuarioCrm,
    //            parameters,
    //           p =>
    //           {
    //               p.Add(outputCodRespuestaImportado, dbType: DbType.Int32, direction: ParameterDirection.Output);
    //               p.Add(outputDesMensajeImportado, dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
    //           },
    //            outputCodRespuestaImportado
    //        );

    //        if (guardarClientePorUsuario > 0)
    //        {
    //            return new OperationResult()
    //            {
    //                CodResultado = guardarClientePorUsuario,
    //                DesResultado = $"Cliente guardado exitosamente: {guardarClientePorUsuario}"
    //            };
    //        }

    //        return new OperationResult() { CodResultado = 0, DesResultado = "Fallo: No se pudo guardar el cliente." };
    //    }
    //    catch (Exception ex)
    //    {
    //        throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
    //    }
    //}

    public async Task<OperationResult> GuardarClientePorUsuarioCrmAsync(ClientCrmGuardarClientePorUsuario request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpGuardarClientePorUsuario parameters = ClientCrmSpGuardarClientePorUsuario.FromRequest(request);

        const string outputDesMensajeImportado = ClientCrmSpGuardarClientePorUsuario.DES_MENSAJE_IMPORTADO;
        const string outputCodRespuestaImportado = ClientCrmSpGuardarClientePorUsuario.COD_RESPUESTA_IMPORTADO;

        try
        {
            var outputResults = await dapperWrapper.ExecuteWithOutputAsync(
                ClientCrmStore.SpGuardarClientePorUsuarioCrm,
                parameters,
                p =>
                {
                    p.Add(outputCodRespuestaImportado, dbType: DbType.Int32, direction: ParameterDirection.Output);
                    p.Add(outputDesMensajeImportado, dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                },
                outputCodRespuestaImportado,
                outputDesMensajeImportado
            );

            // Obtener valores con el nombre limpio (sin @)
            int codigoRespuesta = Convert.ToInt32(outputResults[outputCodRespuestaImportado.TrimStart('@')]);
            string mensajeRespuesta = outputResults[outputDesMensajeImportado.TrimStart('@')]?.ToString() ?? string.Empty;

            if (codigoRespuesta > 0)
            {
                return new OperationResult()
                {
                    CodResultado = codigoRespuesta,
                    DesResultado = mensajeRespuesta
                };
            }

            return new OperationResult()
            {
                CodResultado = codigoRespuesta,
                DesResultado = mensajeRespuesta
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }

    public async Task<OperationResult> GuardarClienteUsuarioCrmAsync(ClientCrmGuardarClienteUsuario request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpGuardarClienteUsuario parameters = ClientCrmSpGuardarClienteUsuario.FromRequest(request);

        const string outputDesMensajeImportado = ClientCrmSpGuardarClienteUsuario.DES_MENSAJE_IMPORTADO;
        const string outputCodRespuestaImportado = ClientCrmSpGuardarClienteUsuario.COD_RESPUESTA_IMPORTADO;

        try
        {
            var outputResults = await dapperWrapper.ExecuteWithOutputAsync(
                ClientCrmStore.SpGuardarClienteUsuarioCrm,
                parameters,
                p =>
                {
                    p.Add(outputCodRespuestaImportado, dbType: DbType.Int32, direction: ParameterDirection.Output);
                    p.Add(outputDesMensajeImportado, dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                },
                outputCodRespuestaImportado,
                outputDesMensajeImportado
            );

            // Obtener valores con el nombre limpio (sin @)
            int codigoRespuesta = Convert.ToInt32(outputResults[outputCodRespuestaImportado.TrimStart('@')]);
            string mensajeRespuesta = outputResults[outputDesMensajeImportado.TrimStart('@')]?.ToString() ?? string.Empty;

            if (codigoRespuesta > 0)
            {
                return new OperationResult()
                {
                    CodResultado = codigoRespuesta,
                    DesResultado = mensajeRespuesta
                };
            }

            return new OperationResult()
            {
                CodResultado = codigoRespuesta,
                DesResultado = mensajeRespuesta
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }
    public async Task<OperationResult> UpdateEstadoReunionPorClienteCrmAsync(ClientCrmUpdateEstadoReunionPorCliente request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpUpdateEstadoReunionPorCliente parameters = ClientCrmSpUpdateEstadoReunionPorCliente.FromRequest(request);

        try {
            await dapperWrapper.QueryAsync<OperationResult>(
               ClientCrmStore.SpUpdateEstadoReunionPorClienteCrm,
               parameters
           );

            return new OperationResult() { CodResultado = 0, DesResultado = "Exito" };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }

    public async Task<OperationResult>DeleteReunionClienteCrmAsync(ClientCrmDeleteReunionCliente request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpDeleteReunionCliente parameters = ClientCrmSpDeleteReunionCliente.FromRequest(request);

        try
        {
            await dapperWrapper.QueryAsync<OperationResult>(
               ClientCrmStore.SpDeleteReunionClienteCrm,
               parameters
           );

            return new OperationResult() { CodResultado = 0, DesResultado = "Exito" };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }
    public async Task<OperationResult> DeleteLlamadaClienteCrmAsync(ClientCrmDeleteLlamadaCliente request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpDeleteLlamadaCliente parameters = ClientCrmSpDeleteLlamadaCliente.FromRequest(request);

        try
        {
            await dapperWrapper.QueryAsync<OperationResult>(
               ClientCrmStore.SpDeleteLlamadaClienteCrm,
               parameters
           );

            return new OperationResult() { CodResultado = 0, DesResultado = "Exito" };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }
    public async Task<OperationResult> DeleteCorreoContactoCrmAsync(ClientCrmDeleteCorreoContacto request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpDeleteCorreoContacto parameters = ClientCrmSpDeleteCorreoContacto.FromRequest(request);

        try
        {
            await dapperWrapper.QueryAsync<OperationResult>(
               ClientCrmStore.SpDeleteCorreoContactoCrm,
               parameters
           );

            return new OperationResult() { CodResultado = 0, DesResultado = "Exito" };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }
    public async Task<ClientCrmGetCorreoContacto_Respuesta> GetCorreoContactoCrmAsync(ClientCrmGetCorreoContacto request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpGetCorreoContacto parameters = ClientCrmSpGetCorreoContacto.FromRequest(request);
        
        try
        {
            IEnumerable<ClientCrmGetCorreoContacto_Respuesta> result = await dapperWrapper.QueryAsync<ClientCrmGetCorreoContacto_Respuesta>(
               ClientCrmStore.SpGetCorreoContactoCrm,
               parameters
           );

            return result?.FirstOrDefault();
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }
    public async Task<OperationResult> DeleteTelefonoContactoCrmAsync(ClientCrmDeleteTelefonoContacto request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpDeleteTelefonoContacto parameters = ClientCrmSpDeleteTelefonoContacto.FromRequest(request);

        try
        {
            await dapperWrapper.QueryAsync<OperationResult>(
               ClientCrmStore.SpDeleteTelefonoContactoCrm,
               parameters
           );

            return new OperationResult() { CodResultado = 0, DesResultado = "Exito" };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }
    public async Task<OperationResult> DeleteDireccionClienteCrmAsync(ClientCrmDeleteDireccionCliente request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpDeleteDireccionCliente parameters = ClientCrmSpDeleteDireccionCliente.FromRequest(request);

        const string outputNumModelaciones = ClientCrmSpDeleteDireccionCliente.NUM_MODELACIONES;

        try
        {
            var outputResults = await dapperWrapper.ExecuteWithOutputAsync(
                ClientCrmStore.SpDeleteDireccionClienteCrm,
                parameters,
                p =>
                {
                    p.Add(outputNumModelaciones, dbType: DbType.Int32, direction: ParameterDirection.Output);
                },
                outputNumModelaciones
            );

            // Obtener valores con el nombre limpio (sin @)
            int codigoRespuesta = Convert.ToInt32(outputResults[outputNumModelaciones.TrimStart('@')]);

            if (codigoRespuesta == 0)
            {
                return new OperationResult()
                {
                    CodResultado = codigoRespuesta,
                    DesResultado = "Se eliminó la direccion satisfactoriamente"
                };
            }

            return new OperationResult()
            {
                CodResultado = codigoRespuesta,
                DesResultado = "No se pudo eliminar la direccion. Tiene modelaciones relacionadas"
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }
    public async Task<ClientCrmGetCorreoPorIdContacto_Respuesta> GetCorreoPorIdContactoCrmAsync(ClientCrmGetCorreoPorIdContacto request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpGetCorreoPorIdContacto parameters = ClientCrmSpGetCorreoPorIdContacto.FromRequest(request);

        try
        {
            IEnumerable<ClientCrmGetCorreoPorIdContacto_Respuesta> result = await dapperWrapper.QueryAsync<ClientCrmGetCorreoPorIdContacto_Respuesta>(
               ClientCrmStore.SpGetCorreoPorIdContactoCrm,
               parameters
           );

            return result?.FirstOrDefault();
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }
}
