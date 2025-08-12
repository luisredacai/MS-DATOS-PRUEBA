namespace Application.DTO.Contacto;

public class ContactoByIdFilterRequestDto
{
    public int idContacto { get; set; }
    public int page { get; set; }
    public int pageSize { get; set; }
}