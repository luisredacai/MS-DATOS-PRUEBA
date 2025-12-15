using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientAddressUpdate
{
    public int CodDireccion { get; set; }
    public int CodCliente { get; set; }
    public string Alias { get; set; }
    public string Direccion { get; set; }
    public string Ubigeo { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public int? CodTipoVia { get; set; }
    public string NombreVia { get; set; }
    public int? CodTipoNum { get; set; }
    public string NombreNum { get; set; }
    public int? CodTipoNiv { get; set; }
    public string NombreNiv { get; set; }
    public int? CodTipoInm { get; set; }
    public string NombreInm { get; set; }
    public string Manzana { get; set; }
    public string Lote { get; set; }
    public int? CodTipoUbi { get; set; }
    public string NombreUbi { get; set; }
    public int? CodTipoSubUbi { get; set; }
    public string NombreSubUbi { get; set; }
    public string Referencia { get; set; }
    public string Sector { get; set; }
    public string Etapa { get; set; }
    public string CodTipoFuncion { get; set; }
    public int? CodTipoClasif { get; set; }
    public int? CodTipoPredef { get; set; }
    public int? CodTipoEstado { get; set; }
    public int EstRegistro { get; set; }
    public string UsuarioCreacion { get; set; }
    public string FechaCreacion { get; set; }
    public string UsuarioActualizacion { get; set; }
    public string FechaActualizacion { get; set; }
    public bool? DireccionVentaDirecta { get; set; }
    public int? CodAnt { get; set; }
    public int? CantPisos { get; set; }
    public int? FlgDireccionFiscal { get; set; }
    public string DescDireccionFiscal { get; set; }
    public int? FlgWinInfraestructura { get; set; }
    public int? NumPisoServicio { get; set; }
    public string DescArchivo { get; set; }
    public string ArchivoCargado { get; set; }
}

