namespace domain.Entities;
public class ClientAddressUpdate
{
    public int CodDireccion { get; set; }
    public int CodCliente { get; set; }
    public string Alias { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Ubigeo { get; set; } = string.Empty;
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public int? CodTipoVia { get; set; }
    public string NombreVia { get; set; } = string.Empty;
    public int? CodTipoNum { get; set; }
    public string NombreNum { get; set; } = string.Empty;
    public int? CodTipoNiv { get; set; }
    public string NombreNiv { get; set; } = string.Empty;
    public int? CodTipoInm { get; set; }
    public string NombreInm { get; set; } = string.Empty;
    public string Manzana { get; set; } = string.Empty;
    public string Lote { get; set; } = string.Empty;
    public int? CodTipoUbi { get; set; }
    public string NombreUbi { get; set; } = string.Empty;
    public int? CodTipoSubUbi { get; set; }
    public string NombreSubUbi { get; set; } = string.Empty;
    public string Referencia { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public string Etapa { get; set; } = string.Empty;
    public string CodTipoFuncion { get; set; } = string.Empty;
    public int? CodTipoClasif { get; set; }
    public int? CodTipoPredef { get; set; }
    public int? CodTipoEstado { get; set; }
    public int EstRegistro { get; set; }
    public string UsuarioCreacion { get; set; } = string.Empty;
    public string FechaCreacion { get; set; } = string.Empty;
    public string UsuarioActualizacion { get; set; } = string.Empty;
    public string FechaActualizacion { get; set; } = string.Empty;
    public bool? DireccionVentaDirecta { get; set; }
    public int? CodAnt { get; set; }
    public int? CantPisos { get; set; }
    public int? FlgDireccionFiscal { get; set; }
    public string DescDireccionFiscal { get; set; } = string.Empty;
    public int? FlgWinInfraestructura { get; set; }
    public int? NumPisoServicio { get; set; }
    public string DescArchivo { get; set; } = string.Empty;
    public string ArchivoCargado { get; set; } = string.Empty;
}
