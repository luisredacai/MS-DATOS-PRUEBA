namespace domain.Entities;

public class EmailCreate
{
    public string DireccionCorreo { get; set; } = string.Empty;
    public int IdTipoCorreo { get; set; }
    public int Estado { get; set; }
    public int UsuarioCreacion { get; set; }
    public int IdContacto { get; set; }
}