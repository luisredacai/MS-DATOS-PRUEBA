namespace api.Application.DTO.Client;

public class ClientUpdateRequestDto
{
    public int IdCliente { get; set; }
    public int IdTipoDocumento { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;
    public string RazonSocial { get; set; } = string.Empty;
    public string NombreComercial { get; set; } = string.Empty;
    public int IdTipoCliente { get; set; }
    public int IdSector { get; set; }
    public int IdTerritorio { get; set; }
    public int IdCategoria { get; set; }
    public int idEstadoCliente { get; set; }
    public int idGrupoEconomico { get; set; }
    public int usuarioModificacion { get; set; }
}
