namespace Domain.Entities;

public class ContactoByIdListResponseDto
{
    public int idCliente { get; set; }
    public int idTipoDocumento { get; set; }
    public string nombreTipoDocumento { get; set; } = string.Empty;
    public string numeroDocumento { get; set; } = string.Empty;
    public string nombreContacto { get; set; } = string.Empty;
    public string apellidoContacto { get; set; } = string.Empty;
    public string nombreTipoContacto { get; set; } = string.Empty;
    public bool autorizado { get; set; }
}