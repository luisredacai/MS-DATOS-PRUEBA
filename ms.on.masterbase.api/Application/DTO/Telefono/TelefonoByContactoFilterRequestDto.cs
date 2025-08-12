namespace Application.DTO.Telefono;

public class TelefonoByContactoFilterRequestDto
{
    public int idContacto { get; set; }
    public int page { get; set; }
    public int pageSize { get; set; }
}