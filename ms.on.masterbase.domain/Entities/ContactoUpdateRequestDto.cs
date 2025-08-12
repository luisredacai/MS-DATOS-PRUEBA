namespace Domain.Entities;

public class ContactoUpdateRequestDto
{
    public int idContacto { get; set; }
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
    public int usuarioModificacion { get; set; }
}