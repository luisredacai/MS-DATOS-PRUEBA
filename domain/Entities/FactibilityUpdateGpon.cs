namespace domain.Entities;

public class FactibilityUpdateGpon
{
    public int? InIdSimulator { get; set; }
    public int? InIdResultadoAsignacion { get; set; }
    public string VcEstadoFactibilidad { get; set; } = string.Empty;
    public string VcObservacion { get; set; } = string.Empty;

}
