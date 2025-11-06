namespace domain.Entities;

public class AddressCreate
{
    public int IdTipoDireccion { get; set; }
    public int IdTipoVia { get; set; }
    public string Alias { get; set; } = string.Empty;
    public string NombreDireccion { get; set; } = string.Empty;
    public string NombreVia { get; set; } = string.Empty;
    public string NumeroVia { get; set; } = string.Empty;
    public string Piso { get; set; } = string.Empty;
    public string NumeroDpto { get; set; } = string.Empty;
    public string Manzana { get; set; } = string.Empty;
    public string Lote { get; set; } = string.Empty;
    public int IdUbigeo { get; set; }
    public string Referencia { get; set; } = string.Empty;
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public int Estado { get; set; }
    public int UsuarioCreacion { get; set; }
    public int IdCliente { get; set; }
    public int EstadoDetalle { get; set; }
}
