namespace domain.Entities;

public class FactibilityList
{
    public int InIdSimulacion { get; set; }
    public int InIdAsignacionSimulacion { get; set; }
    public int? InIdResultadoSimulacion { get; set; }
    public string VcNombreServicio { get; set; } = string.Empty;
    public string VcAlias { get; set; } = string.Empty;
    public string VcUsuarioCreacion { get; set; } = string.Empty;
    public string DtFechaSolicitud { get; set; } = string.Empty;
    public string DtFechaRespuesta { get; set; } = string.Empty;
    public decimal? DeCosto { get; set; }
    public decimal? DeTipoCambio { get; set; }
    public int? InNumeroDia { get; set; }
    public string VcObservacion { get; set; } = string.Empty;
    public string VcTipoTecnologia { get; set; } = string.Empty;
    public string VcEstadoVigencia { get; set; } = string.Empty;
}
