namespace api.Application.DTO.Client;

public class ClientRequestDto
{
    public string RazonSocial { get; set; } = string.Empty;
    public string NombreComercial { get; set; } = string.Empty;
    public int IdTipoDocumento { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;
    public int IdSector { get; set; }
    public int IdCategoria { get; set; }
    public int IdTerritorio { get; set; }
    public int IdEstadoCliente { get; set; }
    public int? UsuarioModificacion { get; set; }
    public int IdGrupoEconomico { get; set; }
    public int IdTipoCliente { get; set; }
    public int? UsuarioCreacion { get; set; }
}
