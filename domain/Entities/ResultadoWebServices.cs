namespace domain.Entities;
public class ResultadoWebServices
{
    public int Status { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty;
    public string DatosWs { get; set; } = string.Empty;
    public string WsUrl { get; set; } = string.Empty;
    public string WsIdTicketProceso { get; set; } = string.Empty;
    public string WsTicket { get; set; } = string.Empty;
    public string WsResponsable { get; set; } = string.Empty;
    public string WsResponse { get; set; } = string.Empty;
}
