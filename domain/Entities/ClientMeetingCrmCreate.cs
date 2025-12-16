namespace domain.Entities;
public class ClientMeetingCrmCreate
{
    public int CodigoCliente { get; set; }
    public string Asunto { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string FechaInicio { get; set; } = string.Empty;
    public string FechaFin { get; set; } = string.Empty;
    public int DuracionHoras { get; set; }
    public int DuracionMinutos { get; set; }
    public string RepetirDiasSemana { get; set; } = string.Empty;
    public int CodigoTipoEstado { get; set; }
    public int CodigoTipoReunion { get; set; }
    public int CodigoTipoRepetirFrecuencia { get; set; }
    public int? RepetirIntervalo { get; set; }
    public int? CodigoTipoRepetir { get; set; }
    public string? RepetirFechaHasta { get; set; }
    public int RepetirCantidad { get; set; }
    public int CodigoTipoHoraAlertaEmergente { get; set; }
    public int CodigoTipoHoraAlertaCorreo { get; set; }
    public int CodigoReunionPadre { get; set; }
    public int EstadoRegistro { get; set; }
    public string UsuarioCreacion { get; set; } = string.Empty;
    public string FechaCreacion { get; set; } = string.Empty;
    public string UsuarioActualizacion { get; set; } = string.Empty;
    public string FechaActualizacion { get; set; } = string.Empty;
    public int IdContactoActividad { get; set; }
    public int? DireccionId { get; set; }
    public int FlgAsignacionReunion { get; set; }
    public int? CodigoMotivoEliminacion { get; set; }
    public string DescripcionMotivoEliminacion { get; set; } = string.Empty;
}
