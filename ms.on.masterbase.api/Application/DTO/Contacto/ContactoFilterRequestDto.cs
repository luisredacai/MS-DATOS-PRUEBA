namespace Application.DTO.Contacto;

public class ContactoFilterRequestDto
{
    public string numeroDocumento { get; set; } = string.Empty;
    public int page { get; set; }
    public int pageSize { get; set; }
}