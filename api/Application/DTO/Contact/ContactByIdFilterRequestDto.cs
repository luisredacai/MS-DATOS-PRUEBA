namespace api.Application.DTO.Contact;

public class ContactByIdFilterRequestDto
{
    public int idContacto { get; set; }
    public int page { get; set; }
    public int pageSize { get; set; }
}