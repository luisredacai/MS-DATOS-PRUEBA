namespace api.Application.DTO.Email;

public class EmailByContactFilterRequestDto
{
    public int idContacto { get; set; }
    public int page { get; set; }
    public int pageSize { get; set; }
}