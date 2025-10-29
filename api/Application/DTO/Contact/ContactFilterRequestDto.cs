namespace api.Application.DTO.Contact;

public class ContactFilterRequestDto
{
    public int idCliente { get; set; }
    public int page { get; set; }
    public int pageSize { get; set; }
}