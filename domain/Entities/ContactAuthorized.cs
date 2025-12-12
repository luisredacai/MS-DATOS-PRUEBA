namespace domain.Entities;

public class ContactAuthorized
{
    public int IdContacto { get; set; }
    public bool EsAutorizado { get; set; }
    public int UsuarioModificacion { get; set; }
}