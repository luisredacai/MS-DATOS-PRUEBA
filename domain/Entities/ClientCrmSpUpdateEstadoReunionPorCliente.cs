namespace domain.Entities;
public class ClientCrmSpUpdateEstadoReunionPorCliente
{
    public int? RORI_COD_CLIENTE { get; set; }

    public static ClientCrmSpUpdateEstadoReunionPorCliente FromRequest(ClientCrmUpdateEstadoReunionPorCliente request)
    {
        return new ClientCrmSpUpdateEstadoReunionPorCliente
        {
            RORI_COD_CLIENTE = request.idCliente
        };
    }
}
