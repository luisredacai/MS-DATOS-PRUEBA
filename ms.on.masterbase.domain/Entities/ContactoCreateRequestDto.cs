namespace Domain.Entities;

public class ContactoCreateRequestDto
{
    public int idTipoContacto { get; set; }
    public int idTipoCargo { get; set; }
    public int idTipoDocumento { get; set; }
    public string numeroDocumento { get; set; } = string.Empty;
    public string primerNombre { get; set; } = string.Empty;
    public string segundoNombre { get; set; } = string.Empty;
    public string apellidoPaterno { get; set; } = string.Empty;
    public string apellidoMaterno { get; set; } = string.Empty;
    public DateTime fechaNacimiento { get; set; }
    public bool esAutorizado { get; set; }
    public int usuarioCreacion { get; set; }
    public int idCliente { get; set; }
    public int estado { get; set; }
}