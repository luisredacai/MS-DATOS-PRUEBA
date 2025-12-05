namespace api.Application.DTO.CreditScore
{
    public sealed class CreditScoreMassiveItemDto
    {
        public int CodTipoPersona { get; set; }
        public int CodTipoDoc { get; set; }
        public string Origen { get; set; } = string.Empty;
        public string NumeroDocumento { get; set; } = string.Empty;
        public int TiempoVigencia { get; set; }
        public string? CorreoUsuario { get; set; }
    }
}
