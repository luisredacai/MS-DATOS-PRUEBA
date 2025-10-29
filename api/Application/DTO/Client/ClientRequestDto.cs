namespace api.Application.DTO.Client;

public class ClientRequestDto
{
    public string razonSocial { get; set; } = string.Empty;
    public string nombreComercial { get; set; } = string.Empty;
    public int idTipoDocumento { get; set; }
    public string numeroDocumento { get; set; } = string.Empty;
    public int idSector { get; set; }
    public int idCategoria { get; set; }
    public int idTerritorio { get; set; }
    public int idEstadoCliente { get; set; }
    public int? usuarioModificacion { get; set; } // Solo para update
    public int idGrupoEconomico { get; set; }
    public int idTipoCliente { get; set; }
    public int? usuarioCreacion { get; set; } // Solo para create
}
