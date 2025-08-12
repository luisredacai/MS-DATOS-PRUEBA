namespace Domain.Entities;

public class DireccionByIdListResponseDto
{
    public int idCliente { get; set; }
    public int idDireccion { get; set; }
    public int idTipoVia { get; set; }
    public string nombreTipoVia { get; set; } = string.Empty;
    public string abreviaturaTipoVia { get; set; } = string.Empty;
    public string descripcionTipoVia { get; set; } = string.Empty;
    public string numeroVia { get; set; } = string.Empty;
    public string piso { get; set; } = string.Empty;
    public string numeroDpto { get; set; } = string.Empty;
    public string manzana { get; set; } = string.Empty;
    public string lote { get; set; } = string.Empty;
    public string codigoUbigeo { get; set; } = string.Empty;
    public int idDepartamento { get; set; }
    public string nombreDepartamento { get; set; } = string.Empty;
    public int idProvincia { get; set; }
    public string nombreProvincia { get; set; } = string.Empty;
    public int idDistrito { get; set; }
    public string nombreDistrito { get; set; } = string.Empty;
    public string referencia { get; set; } = string.Empty;
    public decimal latitud { get; set; }
    public decimal longitud { get; set; }
}
