namespace api.Application.DTO.MasivoProspectTemp
{
    public class ProspectMasivoUpdateRequestDTO
    {
        public int IdMasivoProspecto { get; set; }
        public int? IdArchivoProspecto { get; set; }
        public int? IdTipoDocumento { get; set; }
        public string? NumeroDocumento { get; set; }
        public string? RazonSocial { get; set; }
        public int? IdCategoria { get; set; }
        public int? IdSector { get; set; }
        public int? IdEstadoContribuyente { get; set; }
        public int? IdTerritorio { get; set; }
        public int? IdGrupoEconomico { get; set; }
        public int? IdTipoCliente { get; set; }
        public int? Score { get; set; }
        public int? IdEstadoScore { get; set; }
        public int Estado { get; set; }
        public int IdUsuarioModificacion { get; set; }
    }
}
