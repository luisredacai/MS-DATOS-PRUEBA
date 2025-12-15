using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using domain.Entities;

public class ClientCrmSpGuardarClienteUsuario
{
    public const string DES_MENSAJE_IMPORTADO = "@des_mensaje_importado";
    public const string COD_RESPUESTA_IMPORTADO = "@cod_respuesta_importado";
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