namespace api.Application.DTO.Client;

public class ClientDetailListResponseDto
{
    public int idCliente { get; set; }
    public string numeroDocumento { get; set; } = string.Empty;
    public string razonSocial { get; set; } = string.Empty;
    public int idTipoDocumento { get; set; }
    public string tipoDocumento { get; set; } = string.Empty;
    public int idSector { get; set; }
    public string sector { get; set; } = string.Empty;
    public int idTerritorio { get; set; }
    public string territorio { get; set; } = string.Empty;
    public int idCategoria { get; set; }
    public string categoria { get; set; } = string.Empty;
    public int idEstadoCliente { get; set; }
    public string estadoCliente { get; set; } = string.Empty;
    public int idTipoCliente { get; set; }
    public string tipoCliente { get; set; } = string.Empty;
    public string usuarioCreacion { get; set; } = string.Empty;
    public int idGrupoEconomico { get; set; }
    public string grupoEconomico { get; set; } = string.Empty;
}
