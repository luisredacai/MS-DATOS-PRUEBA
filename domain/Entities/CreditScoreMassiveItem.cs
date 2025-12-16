namespace Domain.Entities
{
    public sealed class CreditScoreMassiveItem
    {
        public int CodTipoPersona { get; init; }
        public int CodTipoDoc { get; init; }
        public string Origen { get; init; } = string.Empty;
        public string NumeroDocumento { get; init; } = string.Empty;
        public int TiempoVigencia { get; init; }
        public string? CorreoUsuario { get; init; }
    }
}
