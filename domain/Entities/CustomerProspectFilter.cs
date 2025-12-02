namespace domain.Entities;

public class CustomerProspectFilter
{
    public int? IdTipoDocumento { get; set; }
    public int? IdSector { get; set; }
    public int? IdTerritorio { get; set; }
    public int? IdCategoria { get; set; }
    public int? IdGrupoEconomico { get; set; }
    public int? IdEstadoRegistro { get; set; }
    public int? IdTipoCliente { get; set; }
    public int? IdEstadoCliente { get; set; }
    public int? IdEstadoContribuyente { get; set; }
    public int Page { get; set; }
    public int Size { get; set; }
}
