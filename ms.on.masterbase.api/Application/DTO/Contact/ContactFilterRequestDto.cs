namespace Application.DTO.Contact;

public class ContactFilterRequestDto
{
    public string numeroDocumento { get; set; } = string.Empty;
    public int page { get; set; }
    public int pageSize { get; set; }
}