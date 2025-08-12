namespace Domain.Entities;

public class DireccionListResponseDto
{
    public int idCliente { get; set; }
    public int idDireccion { get; set; }
    public string nombreVia { get; set; } = string.Empty;
    public int idTipoVia { get; set; }
    public string tipoViaNombre { get; set; } = string.Empty;
    public string tipoViaAbreviatura { get; set; } = string.Empty;
    public string tipoViaDescripcion { get; set; } = string.Empty;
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
}
