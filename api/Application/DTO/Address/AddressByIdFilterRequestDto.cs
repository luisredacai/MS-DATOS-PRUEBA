namespace api.Application.DTO.Address;

public class AddressByIdFilterRequestDto
{
    public int idDireccion { get; set; }
    public int page { get; set; }
    public int pageSize { get; set; }
}
