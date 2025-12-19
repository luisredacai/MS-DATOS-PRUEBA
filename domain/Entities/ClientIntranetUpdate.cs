namespace domain.Entities;

public class ClientIntranetUpdate
{
    public int CodigoCliente { get; set; }
    public int IdClientCp { get; set; }
    public string RazonSocial { get; set; } = string.Empty;
    public string NombreComercial { get; set; } = string.Empty;
    public string Observacion { get; set; } = string.Empty;
    public int CodigoSector { get; set; }
    public int CodigoTerritorio { get; set; }
    public int TipoCliente { get; set; }
    public string Rubro { get; set; } = string.Empty;
    public string NumeroDocumento { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string UsuarioIntranet { get; set; } = string.Empty;
    public string SitioWeb { get; set; } = string.Empty;
    public string FechaAniversario { get; set; }
    public string IdDepartamento { get; set; } = string.Empty;
}