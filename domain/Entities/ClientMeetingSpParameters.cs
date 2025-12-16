namespace domain.Entities;
public class ClientMeetingSpParameters
{
    public static readonly string COD_REUNION = "@COD_REUNION";
    public int RORI_COD_CLIENTE { get; set; }
    public string REUV_ASUNTO { get; set; } = string.Empty;
    public string REUV_DESCRIPCION { get; set; } = string.Empty;
    public string REUD_FECHA_INICIO { get; set; } = string.Empty;
    public string REUD_FECHA_FIN { get; set; } = string.Empty;
    public int REUI_DURACION_HORAS { get; set; }
    public int REUI_DURACION_MINUTOS { get; set; }
    public string REUV_REPETIR_DIAS_SEMANA { get; set; } = string.Empty;
    public int REUI_COD_TIPO_ESTADO { get; set; }
    public int REUI_COD_TIPO_REUNION { get; set; }
    public int REUI_COD_TIPO_REPETIR_FRECUENCIA { get; set; }
    public int? REUI_REPETIR_INTERVALO { get; set; }
    public int? REUI_COD_TIPO_REPETIR { get; set; }
    public string? REUD_REPETIR_FECHA_HASTA { get; set; }
    public int REUI_REPETIR_CANTIDAD { get; set; }
    public int REUI_COD_TIPO_HORA_ALERTA_EMERGENTE { get; set; }
    public int REUI_COD_TIPO_HORA_ALERTA_CORREO { get; set; }
    public int REUI_COD_REUNION_PADRE { get; set; }
    public int REUI_EST_REGISTRO { get; set; }
    public string REUV_USUARIO_CREACION { get; set; } = string.Empty;
    public string REUD_FECHA_CREACION { get; set; } = string.Empty;
    public string REUV_USUARIO_ACTUALIZACION { get; set; } = string.Empty;
    public string REUD_FECHA_ACTUALIZACION { get; set; } = string.Empty;
    public int REUI_IDCONTACTO_ACTIVIDAD { get; set; }
    public int? direccionId { get; set; }
    public int flg_asignacion_reunion { get; set; }
    public int? cod_motivo_eliminacion { get; set; }
    public string? desc_motivo_eliminacion { get; set; }

    public static ClientMeetingSpParameters FromRequest(ClientMeetingCrmCreate request)
    {
        return new ClientMeetingSpParameters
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
    }

}
