namespace domain.Entities;

public class PhoneCreate
{
    public string NumeroTelefono { get; set; } = string.Empty;
    public int IdTipoTelefono { get; set; }
    public int Estado { get; set; }
    public int UsuarioCreacion { get; set; }
    public int IdContacto { get; set; }
}