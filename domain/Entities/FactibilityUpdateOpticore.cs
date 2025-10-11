namespace Domain.Entities;

public class FactibilityUpdateOpticore
{
    public string VcNumeroTicket { get; set; } = String.Empty;
    public string VcEstadoFactibilidad { get; set; } = String.Empty;
    public int? InNumeroDia { get; set; }
    public decimal? DeCosto { get; set; }
    public decimal? DeTipoCambio { get; set; }
    public string VcObservacion { get; set; } = String.Empty;
    public string VcUsuarioRespuesta { get; set; } = String.Empty;
}
