namespace domain.Entities;
public class ClientConsult
{
    public int? CodCliente { get; set; }

}
public class ClientCrmGetRespuesta
{
    public int? CLII_CODIGO_CP { get; set; }
    public int? CLII_CODIGO_CC { get; set; }
    public int CLII_COD_CLIENTE { get; set; }

    public int CLII_COD_TIPO_DOCUMENTO { get; set; }
    public string? CLIV_NUMERO_DOCUMENTO { get; set; }

    public int CLII_COD_TIPO_SECTOR { get; set; }

    public string CLIV_RAZON_SOCIAL { get; set; } = string.Empty;
    public string CLIV_NOMBRE_COMERCIAL { get; set; } = string.Empty;

    public decimal? TIPV_EQUIV_PORCENTAJE { get; set; }

    public string? USUV_COD_USUARIO { get; set; }
    public string? USUV_COD_USUARIO_INTRANET { get; set; }

    public string CLIV_OBSERVACION { get; set; } = string.Empty;
    public string CLIV_SITIO_WEB { get; set; } = string.Empty;

    public string? CLID_ANIVERSARIO { get; set; }

    public string CLIV_USUARIO_CREACION { get; set; } = string.Empty;

    public string CLIV_ES_PROVINCIA { get; set; } = string.Empty;

    public int? CLII_COD_TIPO_CLIENTE { get; set; }
    public int? CLII_COD_TERRITORIO { get; set; }
}