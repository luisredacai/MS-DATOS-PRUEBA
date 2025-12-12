namespace domain.Entities;

public class FactibilityUpdateOpticore
{
    public string VcNumeroTicket { get; set; } = string.Empty;
    public string VcEstadoFactibilidad { get; set; } = string.Empty;
    public int? InNumeroDia { get; set; }
    public decimal? DeCosto { get; set; }
    public decimal? DeTipoCambio { get; set; }
    public string VcObservacion { get; set; } = string.Empty;
    public string VcUsuarioRespuesta { get; set; } = string.Empty;
}
