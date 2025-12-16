namespace domain.Entities;
public class ClientCrmSpGuardarClienteUsuario
{
    public static readonly string DES_MENSAJE_IMPORTADO = "@des_mensaje_importado";
    public static readonly string COD_RESPUESTA_IMPORTADO = "@cod_respuesta_importado";
    public int? PEI_USUARIOID_ACTUAL { get; set; }
    public int? PEI_CLIENTEID { get; set; }
    public int? PEI_POSTVENTAID { get; set; }
    public int? PEI_BTN_POSTVENTA { get; set; }
    public int? PEI_BTN_COMERCIAL { get; set; }
    public string? PEV_USUARIOSESSION { get; set; }

    public static ClientCrmSpGuardarClienteUsuario FromRequest(ClientCrmGuardarClienteUsuario request)
    {
        return new ClientCrmSpGuardarClienteUsuario
        {
            PEI_USUARIOID_ACTUAL = request.UsuarioId_Actual,
            PEI_CLIENTEID = request.ClienteId,
            PEI_POSTVENTAID = request.PostventaId,
            PEI_BTN_POSTVENTA = request.BtnPostventa,
            PEI_BTN_COMERCIAL = request.BtnComercial,
            PEV_USUARIOSESSION = request.UsuarioSession
        };
    }
}
