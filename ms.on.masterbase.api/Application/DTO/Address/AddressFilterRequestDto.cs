namespace Application.DTO.Address;

public class AddressFilterRequestDto
{
    public string numeroDocumento { get; set; } = string.Empty;
    public int page { get; set; }
    public int pageSize { get; set; }
}
