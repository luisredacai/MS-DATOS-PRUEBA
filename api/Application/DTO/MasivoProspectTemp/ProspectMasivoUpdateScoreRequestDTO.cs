namespace api.Application.DTO.MasivoProspectTemp
{
    public class ProspectMasivoUpdateScoreRequestDTO
    {
        public int IdMasivoProspecto { get; set; }
        public int? Score { get; set; }
        public int? IdEstadoScore { get; set; }
        public int IdUsuarioModificacion { get; set; }
    }
}
