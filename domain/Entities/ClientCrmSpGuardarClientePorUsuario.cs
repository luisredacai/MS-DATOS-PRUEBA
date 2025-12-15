using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using domain.Entities;

public class ClientCrmSpGuardarClientePorUsuario
{
    public const string DES_MENSAJE_IMPORTADO = "@des_mensaje_importado";
    public const string COD_RESPUESTA_IMPORTADO = "@cod_respuesta_importado";
    public int? PEI_IDASIGNARCLIENTE { get; set; }
    public int? PEI_CLIENTEID { get; set; }
    public int? PEI_USUARIODE { get; set; }
    public int? PEI_USUARIOA { get; set; }
    public int? PEI_TIPOUSUARIOID { get; set; }
    public string? PEV_USUARIOSESSION { get; set; }

    public static ClientCrmSpGuardarClientePorUsuario FromRequest(ClientCrmGuardarClientePorUsuario request)
    {
        return new ClientCrmSpGuardarClientePorUsuario
        {
            PEI_IDASIGNARCLIENTE = request.IdAsignarCliente,
            PEI_CLIENTEID = request.ClienteId,
            PEI_USUARIODE = request.UsuarioDe,
            PEI_USUARIOA = request.UsuarioA,
            PEI_TIPOUSUARIOID = request.TipoUsuarioId,
            PEV_USUARIOSESSION = request.UsuarioSession
        };
    }
}