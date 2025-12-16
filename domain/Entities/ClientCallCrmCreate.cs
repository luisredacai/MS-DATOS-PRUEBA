namespace domain.Entities;
public class ClientCallCrmCreate
{
    public int CodCliente { get; set; }
    public string Asunto { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int CodTipoEstado { get; set; }
    public int CodTipoLlamada { get; set; }
    public string FechaInicio { get; set; } = string.Empty;
    public string FechaFin { get; set; } = string.Empty;
    public int DuracionHoras { get; set; }
    public int DuracionMinutos { get; set; }
    public int CodTipoRepetirFrecuencia { get; set; }
    public int RepetirIntervalo { get; set; }
    public int? CodTipoRepetir { get; set; }
    public string RepetirFechaHasta { get; set; } = string.Empty;
    public int? RepetirCantidad { get; set; }
    public string RepetirDiasSemana { get; set; } = string.Empty;
    public int CodTipoHoraAlertaEmergente { get; set; }
    public int CodTipoHoraAlertaCorreo { get; set; }
    public int? CodLlamadaPadre { get; set; }
    public int EstRegistro { get; set; }
    public string UsuarioCreacion { get; set; } = string.Empty;
    public string FechaCreacion { get; set; } = string.Empty;
    public string UsuarioActualizacion { get; set; } = string.Empty;
    public string FechaActualizacion { get; set; } = string.Empty;
    public int IdContactoActividad { get; set; }
}
