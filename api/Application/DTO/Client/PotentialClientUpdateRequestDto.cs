namespace api.Application.DTO.Client;

public class PotentialClientUpdateRequestDto
{
    public int idEstadoCliente { get; set; }
    public int usuarioModificacion { get; set; }
    public string numeroDocumento { get; set; } = string.Empty;
}
