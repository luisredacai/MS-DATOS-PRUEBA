namespace api.Application.DTO.Contact;

public class ContactFilterRequestDto
{
    public int IdCliente { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}