namespace api.Application.DTO.MasivoProspectTemp
{
    public class ProspectMasivoUpdateScoreRequestDTO
    {
        public int IdMasivoProspecto { get; set; }
        public int? Score { get; set; }
        public string? TipoCliente { get; set; }
        public string? EstadoScore { get; set; }
        public int IdUsuarioModificacion { get; set; }
    }
}
