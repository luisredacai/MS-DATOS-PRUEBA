using System.ComponentModel.DataAnnotations;

namespace domain.Entities;

public class Client
{
    public int idCliente { get; set; }
    public int idTipoDocumento { get; set; }
    [Required]
    [StringLength(100)]
    public string numeroDocumento { get; set; } = string.Empty;
    [Required]
    [StringLength(255)]
    public string razonSocial { get; set; } = string.Empty;
    [Required]
    [StringLength(255)]
    public string nombreComercial { get; set; } = string.Empty;
    public int idTipoCliente { get; set; }
    public int idSector { get; set; }
    public int idTerritorio { get; set; }
    public int idCategoria { get; set; }
    public int idEstadoCliente { get; set; }
    public int idGrupoEconomico { get; set; }
    public int usuarioCreacion { get; set; }
    public DateTime fechaCreacion { get; set; }
    public int? usuarioModificacion { get; set; }
    public DateTime? fechaModificacion { get; set; }
    public bool esActivo { get; set; } = true;
}
