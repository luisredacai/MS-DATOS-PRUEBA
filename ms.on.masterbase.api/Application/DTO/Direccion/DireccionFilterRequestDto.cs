namespace Application.DTO.Direccion;

public class DireccionFilterRequestDto
{
    public string numeroDocumento { get; set; } = string.Empty;
    public int page { get; set; }
    public int pageSize { get; set; }
}
