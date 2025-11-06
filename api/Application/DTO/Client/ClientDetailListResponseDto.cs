namespace api.Application.DTO.Client;

public class ClientDetailListResponseDto
{
    public int IdCliente { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;
    public string RazonSocial { get; set; } = string.Empty;
    public int IdTipoDocumento { get; set; }
    public int IdSector { get; set; }
    public int IdTerritorio { get; set; }
    public int IdCategoria { get; set; }
    public int IdEstadoCliente { get; set; }
    public int IdTipoCliente { get; set; }
    public string UsuarioCreacion { get; set; } = string.Empty;
    public int IdGrupoEconomico { get; set; }
}
