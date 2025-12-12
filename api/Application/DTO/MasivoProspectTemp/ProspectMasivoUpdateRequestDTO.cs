namespace api.Application.DTO.MasivoProspectTemp
{
    public class ProspectMasivoUpdateRequestDTO
    {
        public int IdMasivoProspecto { get; set; }
        public int? IdArchivoProspecto { get; set; }
        public string? TipoDocumento { get; set; }
        public string? NumeroDocumento { get; set; }
        public string? RazonSocial { get; set; }
        public string? Categoria { get; set; }
        public string? Sector { get; set; }
        public string? EstadoContribuyente { get; set; }
        public string? Territorio { get; set; }
        public string? GrupoEconomico { get; set; }
        public string? TipoCliente { get; set; }
        public int? Score { get; set; }
        public string? EstadoScore { get; set; }
        public int Estado { get; set; }
        public int IdUsuarioModificacion { get; set; }
    }
}
