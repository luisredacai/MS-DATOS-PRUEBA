namespace api.Application.DTO.Client;

public class ClientFilterRequestDto
{
    public string? NumeroDocumento { get; set; }
    public string? RazonSocial { get; set; }
    public int? IdTerritorio { get; set; }
    public int? IdEstadoCliente { get; set; }
    public int? IdTipoCliente { get; set; }
    public int? IdUsuario { get; set; }
    public int? IdCliente { get; set; }
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 50;
    public string? CorreoUsuario { get; set; } = string.Empty;
}
