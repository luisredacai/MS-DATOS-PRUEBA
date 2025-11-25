namespace domain.Entities;

public class ContactCreate
{
    public int IdTipoContacto { get; set; }
    public int IdTipoCargo { get; set; }
    public int IdTipoDocumento { get; set; }
    public string NumeroDocumento { get; set; } = string.Empty;
    public string PrimerNombre { get; set; } = string.Empty;
    public string SegundoNombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string ApellidoMaterno { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public bool EsAutorizado { get; set; }
    public int UsuarioCreacion { get; set; }
    public int IdCliente { get; set; }
    public bool Estado { get; set; } = true;
}