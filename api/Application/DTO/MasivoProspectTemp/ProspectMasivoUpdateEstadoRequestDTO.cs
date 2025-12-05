namespace api.Application.DTO.MasivoProspectTemp
{
    public class ProspectMasivoUpdateEstadoRequestDTO
    {
        public int IdMasivoProspecto { get; set; }
        public int Estado { get; set; }
        public int IdUsuarioModificacion { get; set; }
    }
}
