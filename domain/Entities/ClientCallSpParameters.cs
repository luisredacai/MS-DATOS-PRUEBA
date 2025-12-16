namespace domain.Entities;
public class ClientCallSpParameters
{
    public static readonly string COD_LLAMADA = "@COD_LLAMADA";
    public int ROLI_COD_CLIENTE { get; set; }
    public string LLAV_ASUNTO { get; set; } = string.Empty;
    public string LLAV_DESCRIPCION { get; set; } = string.Empty;
    public int LLAI_COD_TIPO_ESTADO { get; set; }
    public int LLAI_COD_TIPO_LLAMADA { get; set; }
    public string LLAD_FECHA_INICIO { get; set; } = string.Empty;
    public string LLAD_FECHA_FIN { get; set; } = string.Empty;
    public int LLAI_DURACION_HORAS { get; set; }
    public int LLAI_DURACION_MINUTOS { get; set; }
    public int LLAI_COD_TIPO_REPETIR_FRECUENCIA { get; set; }
    public int LLAI_REPETIR_INTERVALO { get; set; }
    public int? LLAI_COD_TIPO_REPETIR { get; set; }
    public string? LLAD_REPETIR_FECHA_HASTA { get; set; }
    public int? LLAI_REPETIR_CANTIDAD { get; set; }
    public string LLAV_REPETIR_DIAS_SEMANA { get; set; } = string.Empty;
    public int LLAI_COD_TIPO_HORA_ALERTA_EMERGENTE { get; set; }
    public int LLAI_COD_TIPO_HORA_ALERTA_CORREO { get; set; }
    public int? LLAI_COD_LLAMADA_PADRE { get; set; }
    public int LLAI_EST_REGISTRO { get; set; }
    public string LLAV_USUARIO_CREACION { get; set; } = string.Empty;
    public string LLAD_FECHA_CREACION { get; set; } = string.Empty;
    public string LLAV_USUARIO_ACTUALIZACION { get; set; } = string.Empty;
    public string LLAD_FECHA_ACTUALIZACION { get; set; } = string.Empty;
    public int LLI_IDCONTACTO_ACTIVIDAD { get; set; }
    public static ClientCallSpParameters FromRequest(ClientCallCrmCreate request)
    {
        return new ClientCallSpParameters
        {
            ROLI_COD_CLIENTE = request.CodCliente,
            LLAV_ASUNTO = request.Asunto,
            LLAV_DESCRIPCION = request.Descripcion,
            LLAI_COD_TIPO_ESTADO = request.CodTipoEstado,
            LLAI_COD_TIPO_LLAMADA = request.CodTipoLlamada,
            LLAD_FECHA_INICIO = request.FechaInicio,
            LLAD_FECHA_FIN = request.FechaFin,
            LLAI_DURACION_HORAS = request.DuracionHoras,
            LLAI_DURACION_MINUTOS = request.DuracionMinutos,
            LLAI_COD_TIPO_REPETIR_FRECUENCIA = request.CodTipoRepetirFrecuencia,
            LLAI_REPETIR_INTERVALO = request.RepetirIntervalo,
            LLAI_COD_TIPO_REPETIR = request.CodTipoRepetir,
            LLAD_REPETIR_FECHA_HASTA = request.RepetirFechaHasta,
            LLAI_REPETIR_CANTIDAD = request.RepetirCantidad,
            LLAV_REPETIR_DIAS_SEMANA = request.RepetirDiasSemana,
            LLAI_COD_TIPO_HORA_ALERTA_EMERGENTE = request.CodTipoHoraAlertaEmergente,
            LLAI_COD_TIPO_HORA_ALERTA_CORREO = request.CodTipoHoraAlertaCorreo,
            LLAI_COD_LLAMADA_PADRE = request.CodLlamadaPadre,
            LLAI_EST_REGISTRO = request.EstRegistro,
            LLAV_USUARIO_CREACION = request.UsuarioCreacion,
            LLAD_FECHA_CREACION = request.FechaCreacion,
            LLAV_USUARIO_ACTUALIZACION = request.UsuarioActualizacion,
            LLAD_FECHA_ACTUALIZACION = request.FechaActualizacion,
            LLI_IDCONTACTO_ACTIVIDAD = request.IdContactoActividad
        };
    }
}
