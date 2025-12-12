using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientCrmUpdate
{
    public int CodigoCliente { get; set; }
    public string RazonSocial { get; set; }
    public string NombreComercial { get; set; }
    public int CodigoTipoDocumento { get; set; }
    public string NumeroDocumento { get; set; }
    public string Siglas { get; set; }
    public string SitioWeb { get; set; }
    public string Observacion { get; set; }
    public string? Aniversario { get; set; }
    public int CodigoTipoSector { get; set; }
    public int CodigoTipoCliente { get; set; }
    public int CodigoTerritorio { get; set; }
    public int CodigoTipoRubro { get; set; }
    public int CodigoTipoCategoria { get; set; }
    public int CodigoTipoEstadoCliente { get; set; }
    public int Excepcion { get; set; }
    public int CodigoClientePadre { get; set; }
    public int CategoriaAutomatica { get; set; }
    public string EsProvincia { get; set; }
    public int? CodigoCC { get; set; }
    public int? CodigoCP { get; set; }
    public int EstadoRegistro { get; set; }
    public string UsuarioCreacion { get; set; }
    public string FechaCreacion { get; set; }
    public string UsuarioActualizacion { get; set; }
    public string FechaActualizacion { get; set; }
    public int NroTrabajadores { get; set; }
    public int NroSedes { get; set; }
    public int? CodigoClienteOrigen { get; set; }
    public int? CodigoClienteCanal { get; set; }
}