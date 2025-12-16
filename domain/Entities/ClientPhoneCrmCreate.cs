namespace domain.Entities;
public class ClientPhoneCrmCreate
{
    public int CodigoTelefono { get; set; }
    public int CodigoCliente { get; set; }
    public string NumeroTelefono { get; set; } = string.Empty;
    public int EsPrincipal { get; set; }
    public string? NumeroAnexo { get; set; }
    public int CodigoTipoTelefono { get; set; }
    public int? CodigoTipoOperador { get; set; }
    public int EstadoRegistro { get; set; }
    public string UsuarioCreacion { get; set; } = string.Empty;
    public string FechaCreacion { get; set; } = string.Empty;
    public string UsuarioActualizacion { get; set; } = string.Empty;
    public string FechaActualizacion { get; set; } = string.Empty;
}
