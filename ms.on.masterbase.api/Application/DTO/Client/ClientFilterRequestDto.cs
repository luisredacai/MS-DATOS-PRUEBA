namespace Application.DTO.Client;

public class ClientFilterRequestDto
{
    public string? numeroDocumento { get; set; }
    public string? razonSocial { get; set; }
    public int? idTerritorio { get; set; }
    public int? idEstadoCliente { get; set; }
    public int? idTipoCliente { get; set; }
    public int? idUsuario { get; set; }
    public int? idCliente { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}
