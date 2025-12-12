namespace api.Application.DTO.Client;

public class UpdateClientTypeRequestDto
{
    public List<int> IdClientes { get; set; } = new List<int>();
    public int IdTipoCliente { get; set; }
    public int UsuarioModificacion { get; set; }
}
