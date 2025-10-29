namespace api.Application.DTO.Phone;

public class PhoneByContactFilterRequestDto
{
    public int idContacto { get; set; }
    public int page { get; set; }
    public int pageSize { get; set; }
}