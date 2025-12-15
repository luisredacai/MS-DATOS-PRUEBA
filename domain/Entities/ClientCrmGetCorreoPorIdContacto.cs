using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;

public class ClientCrmGetCorreoPorIdContacto
{
    public int? contactoId { get; set; }
}
public class ClientCrmGetCorreoPorIdContacto_Respuesta
{
        public int? CORI_COD_CORREO { get; set; }
        public string? CORV_DIRECCION_CORREO { get; set; }
        public string? TIPO_CORREO { get; set; }
        public bool? RCRB_PRINCIPAL { get; set; }
        public bool? RCRB_ENVIO_ALERTA_TELEFONIA { get; set; }
        public bool? flg_acceso_portal { get; set; }
}

