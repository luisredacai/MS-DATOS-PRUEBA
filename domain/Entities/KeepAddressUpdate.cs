namespace domain.Entities;
public class KeepAddressUpdate
{
    public int CodDireccion { get; set; }
    public int CodDireccionCrm { get; set; }
    public int CodCliente { get; set; }
    public string Direccion { get; set; } = string.Empty;
    public string Referencia { get; set; } = string.Empty;
    public string Ubigeo { get; set; } = string.Empty;
    public string Latitud { get; set; } = string.Empty;
    public string Longitud { get; set; } = string.Empty;
    public string TipoVia { get; set; } = string.Empty;
    public string NombreVia { get; set; } = string.Empty;
    public string TipoNumero { get; set; } = string.Empty;
    public string DescripcionNumero { get; set; } = string.Empty;
    public string Fiscal { get; set; }

}
