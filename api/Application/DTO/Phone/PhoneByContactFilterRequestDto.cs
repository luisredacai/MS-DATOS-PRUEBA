namespace api.Application.DTO.Phone;

public class PhoneByContactFilterRequestDto
{
    public int IdContacto { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}