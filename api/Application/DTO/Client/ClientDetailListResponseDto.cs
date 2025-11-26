namespace api.Application.DTO.Client;

public class ClientDetailListResponseDto
{
    public int IdCliente { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;
    public string RazonSocial { get; set; } = string.Empty;
    public int IdTipoDocumento { get; set; }
    public string NombreTipoDocumento { get; set; } = string.Empty;
    public int IdSector { get; set; }
    public string NombreSector { get; set; } = string.Empty;
    public int IdTerritorio { get; set; }
    public string NombreTerritorio { get; set; } = string.Empty;
    public int IdCategoria { get; set; }
    public string DescripcionCategoria { get; set; } = string.Empty;
    public int IdEstadoCliente { get; set; }
    public string NombreEstadoCliente { get; set; } = string.Empty;
    public int IdTipoCliente { get; set; }
    public string DescripcionTipoCliente { get; set; } = string.Empty;
    public int IdGrupoEconomico { get; set; }
    public string NombreGrupoEconomico { get; set; } = string.Empty;
    public string UsuarioCreacion { get; set; } = string.Empty;
}
