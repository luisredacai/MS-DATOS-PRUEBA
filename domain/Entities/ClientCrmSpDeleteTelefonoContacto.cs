using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientCrmSpDeleteTelefonoContacto
{
    public int? RCEI_COD_CONTACTO { get; set; }
    public int? TELI_COD_TELEFONO { get; set; }
    public string? TELV_USUARIO_ACTUALIZACION { get; set; }

    public static ClientCrmSpDeleteTelefonoContacto FromRequest(ClientCrmDeleteTelefonoContacto request)
    {
        return new ClientCrmSpDeleteTelefonoContacto
        {
            RCEI_COD_CONTACTO = request.ContactoId,
            TELI_COD_TELEFONO = request.TelefonoId,
            TELV_USUARIO_ACTUALIZACION = request.UsuarioActualiza
        };
    }
}