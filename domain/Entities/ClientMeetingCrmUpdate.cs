namespace domain.Entities;
public class ClientMeetingCrmUpdate
{
    public int CodigoReunion { get; set; }
    public string Asunto { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int CodigoTipoEstado { get; set; }
    public int CodigoTipoReunion { get; set; }
    public string FechaInicio { get; set; } = string.Empty;
    public string FechaFin { get; set; } = string.Empty;
    public int DuracionHoras { get; set; }
    public int DuracionMinutos { get; set; }
    public int IdContactoActividad { get; set; }
    public int CodigoTipoRepetirFrecuencia { get; set; }
    public int CodigoTipoHoraAlertaEmergente { get; set; }
    public int CodigoTipoHoraAlertaCorreo { get; set; }
    public int EstadoRegistro { get; set; }
    public string UsuarioCreacion { get; set; } = string.Empty;
    public string FechaCreacion { get; set; } = string.Empty;
    public string UsuarioActualizacion { get; set; } = string.Empty;
    public string FechaActualizacion { get; set; } = string.Empty;
    public int? CodigoMotivoEliminacion { get; set; }
    public string? DescripcionMotivoEliminacion { get; set; }
}
