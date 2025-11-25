namespace api.Application.DTO.Address;

public class AddressByIdFilterRequestDto
{
    public int IdDireccion { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
