namespace Application.DTO.Correo;

public class CorreoByContactoFilterRequestDto
{
    public int idContacto { get; set; }
    public int page { get; set; }
    public int pageSize { get; set; }
}