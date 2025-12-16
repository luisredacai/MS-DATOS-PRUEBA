namespace domain.Entities;
public class ClientCrmUpdate
{
    public int CodigoCliente { get; set; }
    public string RazonSocial { get; set; } = string.Empty;
    public string NombreComercial { get; set; } = string.Empty;
    public int CodigoTipoDocumento { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;
    public string Siglas { get; set; } = string.Empty;
    public string SitioWeb { get; set; } = string.Empty;
    public string Observacion { get; set; } = string.Empty;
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
    public string EsProvincia { get; set; } = string.Empty;
    public int? CodigoCC { get; set; }
    public int? CodigoCP { get; set; }
    public int EstadoRegistro { get; set; }
    public string UsuarioCreacion { get; set; } = string.Empty;
    public string FechaCreacion { get; set; } = string.Empty;
    public string UsuarioActualizacion { get; set; } = string.Empty;
    public string FechaActualizacion { get; set; } = string.Empty;
    public int NroTrabajadores { get; set; }
    public int NroSedes { get; set; }
    public int? CodigoClienteOrigen { get; set; }
    public int? CodigoClienteCanal { get; set; }
}
