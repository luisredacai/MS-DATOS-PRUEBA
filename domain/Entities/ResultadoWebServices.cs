namespace domain.Entities;
public class ResultadoWebServices
{
    public int status { get; set; }
    public string message { get; set; } = string.Empty;
    public string data { get; set; } = string.Empty;
    public string datosws { get; set; } = string.Empty;
    public string wsUrl { get; set; } = string.Empty;
    public string wsIdTicketProceso { get; set; } = string.Empty;
    public string wsTicket { get; set; } = string.Empty;
    public string wsResponsable { get; set; } = string.Empty;

    public string wsresponse { get; set; } = string.Empty;
}
