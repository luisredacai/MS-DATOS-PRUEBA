namespace api.Application.DTO.Email;

public class EmailByContactFilterRequestDto
{
    public int IdContacto { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}