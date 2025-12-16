using System.ComponentModel.DataAnnotations;

namespace domain.Entities;

public class Client
{
    public int IdCliente { get; set; }
    public int IdTipoDocumento { get; set; }
    [Required]
    [StringLength(100)]
    public string NumeroDocumento { get; set; } = string.Empty;
    [Required]
    [StringLength(255)]
    public string RazonSocial { get; set; } = string.Empty;
    [Required]
    [StringLength(255)]
    public string NombreComercial { get; set; } = string.Empty;
    public int IdTipoCliente { get; set; }
    public int IdSector { get; set; }
    public int IdTerritorio { get; set; }
    public int IdCategoria { get; set; }
    public int IdEstadoCliente { get; set; }
    public int IdGrupoEconomico { get; set; }
    public int UsuarioCreacion { get; set; }
    public DateTime FechaCreacion { get; set; }
    public int? UsuarioModificacion { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public bool EsActivo { get; set; } = true;
}
