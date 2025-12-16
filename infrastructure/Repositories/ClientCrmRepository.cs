using domain.Common;
using domain.Entities;
using domain.RepositoriesInterfaces;
using infrastructure.Exceptions;
using infrastructure.Persistence;
using infrastructure.Utils;
using System.Data;
using static infrastructure.Utils.StoredProcedureNames;

namespace infrastructure.Repositories;
public  class ClientCrmRepository:IClientCrmRepository
{
    private readonly IDapperWrapper dapperWrapper;
    public ClientCrmRepository(IDapperWrapper dapperWrapper, IMongoWrapper mongoWrapper)
    {
        this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
        
        if (mongoWrapper == null)
        {
            throw new ArgumentNullException(nameof(mongoWrapper));
        }
    }
    public async Task<OperationResult> CreateClientCrmAsync(ClientCrmCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpParameters parameters = ClientCrmSpParameters.FromRequest(request);

        string outputCliiCodCliente = ClientCrmSpParameters.CLII_COD_CLIENTE;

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
                return new OperationResult
                {
                    CodResultado = newClientId,
                    DesResultado = $"Cliente creado exitosamente. ID: {newClientId}"
                };
            }

            return new OperationResult {
                CodResultado = 0, 
                DesResultado = "Fallo: No se generó un ID de cliente." 
            };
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

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success 
            };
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

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success };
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

        string outputCodReunion = ClientMeetingSpParameters.COD_REUNION;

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
                return new OperationResult
                {
                    CodResultado = newCodReunion,
                    DesResultado = $"Cliente reunion creado exitosamente. ID: {newCodReunion}"
                };
            }

            return new OperationResult {
                CodResultado = 0,
                DesResultado = "Fallo: No se generó un ID de Cliente reunion."
            };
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

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success
            };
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

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateFactibility, ex);
        }
    }

    public async Task<OperationResult> UpdateClientCallCrmAsync(ClientCallUpdate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        object parameters = new
        {
            LLAI_COD_LLAMADA = request.CodLlamada,
            LLAV_ASUNTO = request.Asunto,
            LLAV_DESCRIPCION = request.Descripcion,
            LLAI_COD_TIPO_ESTADO = request.CodTipoEstado,
            LLAI_COD_TIPO_LLAMADA = request.CodTipoLlamada,
            LLAD_FECHA_INICIO = request.FechaInicio,
            LLAD_FECHA_FIN = request.FechaFin,
            LLAI_DURACION_HORAS = request.DuracionHoras,
            LLAI_DURACION_MINUTOS = request.DuracionMinutos,
            LLAI_COD_TIPO_REPETIR_FRECUENCIA = request.CodTipoRepetirFrecuencia,
            LLAI_COD_TIPO_HORA_ALERTA_EMERGENTE = request.CodTipoHoraAlertaEmergente,
            LLAI_COD_TIPO_HORA_ALERTA_CORREO = request.CodTipoHoraAlertaCorreo,
            LLAI_EST_REGISTRO = request.EstRegistro,
            LLAV_USUARIO_CREACION = request.UsuarioCreacion,
            LLAD_FECHA_CREACION = request.FechaCreacion,
            LLAV_USUARIO_ACTUALIZACION = request.UsuarioActualizacion,
            LLAD_FECHA_ACTUALIZACION = request.FechaActualizacion,
            LLI_IDCONTACTO_ACTIVIDAD = request.IdContactoActividad
        };

        try
        {
            await dapperWrapper.QueryAsync<OperationResult>(
              ClientCrmStore.SpActualizaClienteCallCrm,
              parameters
          );

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateFactibility, ex);
        }
    }

    public async Task<OperationResult> UpdateClientAddressCrmAsync(ClientAddressUpdate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        object parameters = new
        {
            DIRI_COD_DIRECCION = request.CodDireccion,
            RCDI_COD_CLIENTE = request.CodCliente,
            DIRV_ALIAS = request.Alias,
            DIRV_DIRECCION = request.Direccion,
            DIRC_UBIGEO = request.Ubigeo,
            DIRN_LATITUD = request.Latitud,
            DIRN_LONGITUD = request.Longitud,
            DIRI_COD_TIPO_VIA = request.CodTipoVia,
            DIRV_NOMBRE_VIA = request.NombreVia,
            DIRI_COD_TIPO_NUM = request.CodTipoNum,
            DIRV_NOMBRE_NUM = request.NombreNum,
            DIRI_COD_TIPO_NIV = request.CodTipoNiv,
            DIRV_NOMBRE_NIV = request.NombreNiv,
            DIRI_COD_TIPO_INM = request.CodTipoInm,
            DIRV_NOMBRE_INM = request.NombreInm,
            DIRV_MANZANA = request.Manzana,
            DIRV_LOTE = request.Lote,
            DIRI_COD_TIPO_UBI = request.CodTipoUbi,
            DIRV_NOMBRE_UBI = request.NombreUbi,
            DIRI_COD_TIPO_SUB_UBI = request.CodTipoSubUbi,
            DIRV_NOMBRE_SUB_UBI = request.NombreSubUbi,
            DIRV_REFERENCIA = request.Referencia,
            DIRV_SECTOR = request.Sector,
            DIRV_ETAPA = request.Etapa,
            DIRV_COD_TIPO_FUNCION = request.CodTipoFuncion,
            DIRI_COD_TIPO_CLASIF = request.CodTipoClasif,
            DIRI_COD_TIPO_PREDEF = request.CodTipoPredef,
            DIRI_COD_TIPO_ESTADO = request.CodTipoEstado,
            DIRI_EST_REGISTRO = request.EstRegistro,
            DIRV_USUARIO_CREACION = request.UsuarioCreacion,
            DIRD_FECHA_CREACION = request.FechaCreacion,
            DIRV_USUARIO_ACTUALIZACION = request.UsuarioActualizacion,
            DIRD_FECHA_ACTUALIZACION = request.FechaActualizacion,
            DIRB_DIRECCION_VENTA_DIRECTA = request.DireccionVentaDirecta,
            DIRI_COD_ANT = request.CodAnt,
            DIRI_CANT_PISOS = request.CantPisos,
            flg_direccion_fiscal_p = request.FlgDireccionFiscal,
            desc_direccion_fiscal = request.DescDireccionFiscal,
            flg_win_infraestructura_p = request.FlgWinInfraestructura,
            num_piso_servicio_p = request.NumPisoServicio,
            desc_archivo_p = request.DescArchivo,
            archivo_cargado_p = request.ArchivoCargado
        };

        try
        {
            await dapperWrapper.QueryAsync<OperationResult>(
              ClientCrmStore.SpActualizaClienteDireccionCrm,
              parameters
          );

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateFactibility, ex);
        }
    }

    public async Task<OperationResult> CreateClientAddressCrmAsync(ClientAddressCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientAddressSpParameters parameters = ClientAddressSpParameters.FromRequest(request);

        string outputDiriCodDireccion = ClientAddressSpParameters.DIRI_COD_DIRECCION;

        try
        {
            int newCodReunion = await dapperWrapper.ExecuteWithOutputAndInputAsync<ClientAddressSpParameters, int>(
                ClientCrmStore.SpCrearClienteDireccionCrm,
                parameters,
                p => p.Add(outputDiriCodDireccion, dbType: DbType.Int32, direction: ParameterDirection.Output),
                outputDiriCodDireccion
            );

            if (newCodReunion > 0)
            {
                return new OperationResult {
                    CodResultado = newCodReunion,
                    DesResultado = $"Cliente direccion creado exitosamente. ID: {newCodReunion}"
                };
            }

            return new OperationResult {
                CodResultado = 0,
                DesResultado = "Fallo: No se generó un ID de Cliente direccion."
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }
    
    public async Task<OperationResult> CreateClientContactCrmAsync(ClientContactCrmCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientContactSpParameters parameters = ClientContactSpParameters.FromRequest(request);

        string outputRcciCodContacto = ClientContactSpParameters.RCCI_COD_CONTACTO;

        try
        {
            int newCodReunion = await dapperWrapper.ExecuteWithOutputAndInputAsync<ClientContactSpParameters, int>(
                ClientCrmStore.SpCrearClienteContactoCrm,
                parameters,
                p => p.Add(outputRcciCodContacto, dbType: DbType.Int32, direction: ParameterDirection.Output),
                outputRcciCodContacto
            );

            if (newCodReunion > 0)
            {
                return new OperationResult
                {
                    CodResultado = newCodReunion,
                    DesResultado = $"Cliente contacto creado exitosamente. ID: {newCodReunion}"
                };
            }

            return new OperationResult {
                CodResultado = 0,
                DesResultado = "Fallo: No se generó un ID de Cliente contacto."
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }

    public async Task<OperationResult> CreateClientCallCrmAsync(ClientCallCrmCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCallSpParameters parameters = ClientCallSpParameters.FromRequest(request);

        string outputCodLlamada = ClientCallSpParameters.COD_LLAMADA;

        try
        {
            int newCodReunion = await dapperWrapper.ExecuteWithOutputAndInputAsync<ClientCallSpParameters, int>(
                ClientCrmStore.SpCrearClienteLlamadaCrm,
                parameters,
                p => p.Add(outputCodLlamada, dbType: DbType.Int32, direction: ParameterDirection.Output),
                outputCodLlamada
            );

            if (newCodReunion > 0)
            {
                return new OperationResult
                {
                    CodResultado = newCodReunion,
                    DesResultado = $"Cliente llamada creado exitosamente. ID: {newCodReunion}"
                };
            }

            return new OperationResult {
                CodResultado = 0,
                DesResultado = "Fallo: No se generó un ID de Cliente llamada."
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }

    public async Task<OperationResult> CreateCorreoContactCrmAsync(CorreoContactCrmCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        object parameters = new
        {
            RCRI_COD_CONTACTO = request.CodContacto,
            CORV_DIRECCION_CORREO = request.DireccionCorreo,
            RCRV_TIPO_CORREO = request.TipoCorreo,
            RCRB_PRINCIPAL = request.Principal,
            RCRB_ENVIO_ALERTA_TELEFONIA = request.EnvioAlertaTelefonia,
            CORI_EST_REGISTRO = request.EstRegistro,
            CORV_USUARIO_CREACION = request.UsuarioCreacion,
            CORD_FECHA_CREACION = request.FechaCreacion,
            CORV_USUARIO_ACTUALIZACION = request.UsuarioActualizacion,
            CORD_FECHA_ACTUALIZACION = request.FechaActualizacion,
            flg_acceso_portal = request.FlgAccesoPortal.HasValue,
            MODULES = request.Modules
        };

        try
        {
            await dapperWrapper.QueryAsync<OperationResult>(
               ClientCrmStore.SpCrearCorreoContactoCrm,
               parameters
           );

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }

    public async Task<OperationResult> CreatePhoneContactCrmAsync(PhoneContactCrmCreate request)
    {
        ArgumentNullException.ThrowIfNull(request);

        object parameters = new
        {
            RCEI_COD_CONTACTO = request.CodContacto,
            RCEB_PRINCIPAL = request.EsPrincipal,
            TELV_NUMERO_TELEFONO = request.NumeroTelefono,
            TELV_NUMERO_ANEXO = request.NumeroAnexo,
            TELI_COD_TIPO_TELEFONO = request.CodTipoTelefono,
            TELI_COD_TIPO_OPERADOR = request.CodTipoOperador,
            TELI_EST_REGISTRO = request.EstRegistro,
            TELV_USUARIO_CREACION = request.UsuarioCreacion,
            TELD_FECHA_CREACION = request.FechaCreacion,
            TELV_USUARIO_ACTUALIZACION = request.UsuarioActualizacion,
            TELD_FECHA_ACTUALIZACION = request.FechaActualizacion
        };

        try
        {
            await dapperWrapper.QueryAsync<OperationResult>(
               ClientCrmStore.SpCrearTelefonoContactoCrm,
               parameters
           );

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }

    public async Task<OperationResult> DeleteCorreoClientCrmAsync(ClientCorreoCrmDelete request)
    {
        ArgumentNullException.ThrowIfNull(request);

        object parameters = new
        {
            RCOI_COD_CORREO = request.CodCorreo,
        };

        try
        {
            await dapperWrapper.QueryAsync<OperationResult>(
               ClientCrmStore.SpEliminarCorreoClienteCrm,
               parameters
           );

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }

    public async Task<OperationResult> DeletePhoneClientCrmAsync(ClientPhoneCrmDelete request)
    {
        ArgumentNullException.ThrowIfNull(request);

        object parameters = new
        {
            RCTI_COD_TELEFONO = request.CodTelefono,
        };

        try
        {
            await dapperWrapper.QueryAsync<OperationResult>(
               ClientCrmStore.SpEliminarTelefonoClienteCrm,
               parameters
           );

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
        }
    }

    public async Task<OperationResult> GuardarClientePorUsuarioCrmAsync(ClientCrmGuardarClientePorUsuario request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpGuardarClientePorUsuario parameters = ClientCrmSpGuardarClientePorUsuario.FromRequest(request);

        string outputDesMensajeImportado = ClientCrmSpGuardarClientePorUsuario.DES_MENSAJE_IMPORTADO;
        string outputCodRespuestaImportado = ClientCrmSpGuardarClientePorUsuario.COD_RESPUESTA_IMPORTADO;

        try
        {
            Dictionary<string, object> outputResults = await dapperWrapper.ExecuteWithOutputAsync(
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
                return new OperationResult
                {
                    CodResultado = codigoRespuesta,
                    DesResultado = mensajeRespuesta
                };
            }

            return new OperationResult
            {
                CodResultado = codigoRespuesta,
                DesResultado = mensajeRespuesta
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GuardarClientePorUsuario, ex);
        }
    }

    public async Task<OperationResult> GuardarClienteUsuarioCrmAsync(ClientCrmGuardarClienteUsuario request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpGuardarClienteUsuario parameters = ClientCrmSpGuardarClienteUsuario.FromRequest(request);

        string outputDesMensajeImportado = ClientCrmSpGuardarClienteUsuario.DES_MENSAJE_IMPORTADO;
        string outputCodRespuestaImportado = ClientCrmSpGuardarClienteUsuario.COD_RESPUESTA_IMPORTADO;

        try
        {
            Dictionary<string, object> outputResults = await dapperWrapper.ExecuteWithOutputAsync(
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
                return new OperationResult
                {
                    CodResultado = codigoRespuesta,
                    DesResultado = mensajeRespuesta
                };
            }

            return new OperationResult
            {
                CodResultado = codigoRespuesta,
                DesResultado = mensajeRespuesta
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.GuardarClienteUsuario, ex);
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

            return new OperationResult { CodResultado = 0, DesResultado = ConstantHelpers.Success };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.UpdateEstadoReunionPorCliente, ex);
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

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.DeleteReunionCliente, ex);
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

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.DeleteLlamadaCliente, ex);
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

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.DeleteCorreoContacto, ex);
        }
    }
    public async Task<ClientCrmGetCorreoContacto_Respuesta> GetCorreoContactoCrmAsync(ClientCrmGetCorreoContacto request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpGetCorreoContacto parameters = ClientCrmSpGetCorreoContacto.FromRequest(request);
        string MensajeError = OperationMessages.RepositoryErrors.GetCorreoContacto;
        
        try
        {
            IEnumerable<ClientCrmGetCorreoContacto_Respuesta> result = await dapperWrapper.QueryAsync<ClientCrmGetCorreoContacto_Respuesta>(
               ClientCrmStore.SpGetCorreoContactoCrm,
               parameters
           );

            if (!result.Any()){
                MensajeError = "No se encontraron datos para ese Id de correo";
                throw new InvalidOperationException(MensajeError);
            }
            return result?.FirstOrDefault();
        }
        catch (Exception ex)
        {
            throw new RepositoryException(MensajeError, ex);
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

            return new OperationResult {
                CodResultado = 0,
                DesResultado = ConstantHelpers.Success
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.DeleteTelefonoContacto, ex);
        }
    }
    public async Task<OperationResult> DeleteDireccionClienteCrmAsync(ClientCrmDeleteDireccionCliente request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpDeleteDireccionCliente parameters = ClientCrmSpDeleteDireccionCliente.FromRequest(request);

        string outputNumModelaciones = ClientCrmSpDeleteDireccionCliente.NUM_MODELACIONES;

        try
        {
            Dictionary<String, object> outputResults = await dapperWrapper.ExecuteWithOutputAsync(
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
                return new OperationResult
                {
                    CodResultado = codigoRespuesta,
                    DesResultado = "Se eliminó la direccion satisfactoriamente"
                };
            }

            return new OperationResult
            {
                CodResultado = codigoRespuesta,
                DesResultado = "No se pudo eliminar la direccion. Tiene modelaciones relacionadas"
            };
        }
        catch (Exception ex)
        {
            throw new RepositoryException(OperationMessages.RepositoryErrors.DeleteDireccionCliente, ex);
        }
    }
    public async Task<ClientCrmGetCorreoPorIdContacto_Respuesta> GetCorreoPorIdContactoCrmAsync(ClientCrmGetCorreoPorIdContacto request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ClientCrmSpGetCorreoPorIdContacto parameters = ClientCrmSpGetCorreoPorIdContacto.FromRequest(request);
        string MensajeError = OperationMessages.RepositoryErrors.GetCorreoPorIdContacto;

        try
        {
            IEnumerable<ClientCrmGetCorreoPorIdContacto_Respuesta> result = await dapperWrapper.QueryAsync<ClientCrmGetCorreoPorIdContacto_Respuesta>(
               ClientCrmStore.SpGetCorreoPorIdContactoCrm,
               parameters
           );

            if (!result.Any())
            {
                MensajeError = "No se encontraron datos para ese Id de contacto";
                throw new InvalidOperationException(MensajeError);
            }

            return result?.FirstOrDefault();
        }
        catch (Exception ex)
        {
            throw new RepositoryException(MensajeError, ex);
        }
    }
}
