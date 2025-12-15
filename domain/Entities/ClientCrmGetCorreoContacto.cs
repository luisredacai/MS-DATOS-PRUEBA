using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientCrmGetCorreoContacto
{
    public int? CorreoId { get; set; }
}
public class ClientCrmGetCorreoContacto_Respuesta
{
    public string? CORV_DIRECCION_CORREO { get; set; }
    public bool? RCRB_PRINCIPAL { get; set; }
    public int? CORI_COD_CORREO { get; set; }
    public bool? RCRB_ENVIO_ALERTA_TELEFONIA { get; set; }
    public string? RCRV_TIPO_CORREO { get; set; }
    public bool? flg_acceso_portal { get; set; }
    public string MODULOS { get; set; }
}


