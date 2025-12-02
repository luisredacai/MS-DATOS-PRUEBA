namespace api.Application.DTO.Client;

public class CustomerProspectResponseDto
{
    public int IdCliente { get; set; }
    public string NombreTipoDocumento { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string RazonSocial { get; set; } = string.Empty;
    public int IdSector { get; set; }
    public string NombreSector { get; set; } = string.Empty;
    public int IdTerritorio { get; set; }
    public string NombreTerritorio { get; set; } = string.Empty;
    public int IdCategoria { get; set; }
    public string NombreCategoria { get; set; } = string.Empty;
    public int IdGrupoEconomico { get; set; }
    public string NombreGrupoEconomico { get; set; } = string.Empty;
    public int PuntajeCrediticio { get; set; }
    public string NombreEstRegCliente { get; set; } = string.Empty;
    public int IdTipoCliente { get; set; }
    public string NombreTipoCliente { get; set; } = string.Empty;
    public string NombreComercial { get; set; } = string.Empty;
    public string NombreSubgerente { get; set; } = string.Empty;
    public string NombreEstadoCliente { get; set; } = string.Empty;
    public string NombreEstadoCircuito { get; set; } = string.Empty;
    public string NombreEstadoContribuyente { get; set; } = string.Empty;
}
