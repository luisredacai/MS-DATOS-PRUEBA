namespace Domain.Entities;

public class DireccionCreateRequestDto
{
    public int idTipoDireccion { get; set; }
    public int idTipoVia { get; set; }
    public string nombreVia { get; set; } = string.Empty;
    public string numeroVia { get; set; } = string.Empty;
    public string piso { get; set; } = string.Empty;
    public string numeroDpto { get; set; } = string.Empty;
    public string manzana { get; set; } = string.Empty;
    public string lote { get; set; } = string.Empty;
    public int idUbigeo { get; set; }
    public string referencia { get; set; } = string.Empty;
    public decimal latitud { get; set; }
    public decimal longitud { get; set; }
    public int estado { get; set; }
    public int usuarioCreacion { get; set; }
    public int idCliente { get; set; }
    public int estadoDetalle { get; set; }
}
