namespace domain.Entities;
public class ClientPhoneCrmCreate
{
    public int CodigoTelefono { get; set; }
    public int CodigoCliente { get; set; }
    public string NumeroTelefono { get; set; }
    public int EsPrincipal { get; set; }
    public string? NumeroAnexo { get; set; }
    public int CodigoTipoTelefono { get; set; }
    public int? CodigoTipoOperador { get; set; }
    public int EstadoRegistro { get; set; }
    public string UsuarioCreacion { get; set; }
    public string FechaCreacion { get; set; }
    public string UsuarioActualizacion { get; set; }
    public string FechaActualizacion { get; set; }
}
