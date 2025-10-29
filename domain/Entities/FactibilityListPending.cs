namespace domain.Entities;

public class FactibilityListPending
{
    public int InIdSimulacion { get; set; }
    public int InIdAsignacionSimulacion { get; set; }
    public int InIdResultadoAsignacionCliente { get; set; }
    public int? InIdTipoTecnologia { get; set; }
    public int? InIdServicio { get; set; }
    public string VcNombreServicio { get; set; } = string.Empty;
    public string VcAlias { get; set; } = string.Empty;
    public decimal? DeLatitud { get; set; }
    public decimal? DeLongitud { get; set; }
    public string VcUsuarioCreacion { get; set; } = string.Empty;
    public int? BiEsProvincia { get; set; }
    public string VcMedioFisico { get; set; } = string.Empty;
    public string VcNombreProvincia { get; set; } = string.Empty;
    public int? InTieneHilo { get; set; }
    public int? InTipoInstalacion { get; set; }
    public string VcTicketReenvio { get; set; } = string.Empty;
    public string VcRazonSocial { get; set; } = string.Empty;
    public string VcNumeroDocumento { get; set; } = string.Empty;
}
