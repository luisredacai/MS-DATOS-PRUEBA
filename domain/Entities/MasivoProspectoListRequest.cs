namespace domain.Entities
{
    public class MasivoProspectoListRequest
    {
        public int IdLote { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
