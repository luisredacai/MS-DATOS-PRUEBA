namespace Domain.Entities;

public class ContactoAutorizadoRequestDto
{
    public int idContacto { get; set; }
    public bool esAutorizado { get; set; }
    public int usuarioModificacion { get; set; }
}