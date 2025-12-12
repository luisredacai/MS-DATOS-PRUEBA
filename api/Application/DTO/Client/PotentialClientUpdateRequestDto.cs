namespace api.Application.DTO.Client;

public class PotentialClientUpdateRequestDto
{
    public int IdEstadoCliente { get; set; }
    public int UsuarioModificacion { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;
}
