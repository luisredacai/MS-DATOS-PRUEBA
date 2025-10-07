namespace Domain.Entities;

public class ContactAuthorized
{
    public int idContacto { get; set; }
    public bool esAutorizado { get; set; }
    public int usuarioModificacion { get; set; }
}