namespace domain.Entities;

public class EmailCreate
{
    public string direccionCorreo { get; set; } = string.Empty;
    public int idTipoCorreo { get; set; }
    public int estado { get; set; }
    public int usuarioCreacion { get; set; }
    public int idContacto { get; set; }
}