namespace domain.Entities;

public class FiscalInformation
{
    public int IdInformacionFiscal { get; set; }
    public int IdTipoDocumento { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;
    public string RazonSocial { get; set; } = string.Empty;
    public int IdGrupoEconomico { get; set; }
    public int IdSector { get; set; }
    public int IdTerritorio { get; set; }
    public int IdCategoria { get; set; }
    public int IdEstadoContribuyente { get; set; }
}
