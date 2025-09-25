namespace Domain.Entities;

public class FactibilityUpdateGpon
{
    public int? InIdSimulator { get; set; }
    public int? InIdResultadoAsignacion { get; set; }
    public string VcEstadoFactibilidad { get; set; } = String.Empty;
    public string VcObservacion { get; set; } = String.Empty;

}
