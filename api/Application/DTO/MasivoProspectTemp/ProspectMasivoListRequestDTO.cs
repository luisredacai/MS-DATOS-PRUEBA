namespace api.Application.DTO.MasivoProspectTemp
{
    public class ProspectMasivoListRequestDTO
    {
        public int IdUsuarioCreacion { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
