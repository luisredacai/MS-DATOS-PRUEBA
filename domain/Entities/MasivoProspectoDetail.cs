namespace domain.Entities;

public class MasivoProspectoDetail
{
    public int IdMasivo { get; set; }
    public int? IdTipoDoc { get; set; }
    public string? NumeroDocumento { get; set; }
    public string? RazonSocial { get; set; }
    public int? IdCategoria { get; set; }
    public int? IdSector { get; set; }
    public int IdEstadoContribuyente { get; set; }
    public int IdTerritorio { get; set; }
    public int? IdGrupoEconomico { get; set; }
    public int? IdTipoCliente { get; set; }
    public int? Score { get; set; }
    public int? InEstadoScore { get; set; }
}

