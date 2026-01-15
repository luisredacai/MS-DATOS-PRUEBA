using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domain.Entities;
public class DireccionConsult
{
    public int? CodDireccion { get; set; }
}

public class DireccionGetRespuesta
{
    public int? CLII_CODIGO_CP { get; set; }
    public int? CLII_CODIGO_CC { get; set; }
    public int CLII_COD_CLIENTE { get; set; }

    public int? CLII_COD_TIPO_DOCUMENTO { get; set; }
    public string? CLIV_NUMERO_DOCUMENTO { get; set; }

    public int? CLII_COD_TIPO_SECTOR { get; set; }

    public string CLIV_RAZON_SOCIAL { get; set; } = string.Empty;
    public string CLIV_NOMBRE_COMERCIAL { get; set; } = string.Empty;

    public string? TIPV_EQUIV_PORCENTAJE { get; set; }

    public string? USUV_COD_USUARIO { get; set; }
    public string? USUV_COD_USUARIO_INTRANET { get; set; }

    public string? CLIV_OBSERVACION { get; set; }
    public string? CLIV_SITIO_WEB { get; set; }

    public DateTime? CLID_ANIVERSARIO { get; set; }

    public string CLIV_USUARIO_CREACION { get; set; } = string.Empty;
    public string CLIV_ES_PROVINCIA { get; set; } = string.Empty;

    public int? CLII_COD_TIPO_CLIENTE { get; set; }
    public int? CLII_COD_TERRITORIO { get; set; }

}