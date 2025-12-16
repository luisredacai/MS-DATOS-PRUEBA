namespace domain.Entities;
public class ClientCrmSpParameters
{
    public static readonly string CLII_COD_CLIENTE = "@CLII_COD_CLIENTE";
    public string CLIV_RAZON_SOCIAL { get; set; } = string.Empty;
    public string CLIV_NOMBRE_COMERCIAL { get; set; } = string.Empty;
    public int CLII_COD_TIPO_DOCUMENTO { get; set; }
    public string CLIV_NUMERO_DOCUMENTO { get; set; } = string.Empty;
    public string CLIV_SIGLAS { get; set; } = string.Empty;
    public string? CLID_ANIVERSARIO { get; set; }
    public int CLII_COD_TIPO_SECTOR { get; set; }
    public int CLII_COD_TIPO_CLIENTE { get; set; }
    public int CLII_COD_TERRITORIO { get; set; }
    public int CLII_COD_TIPO_RUBRO { get; set; }
    public int CLII_COD_TIPO_CATEGORIA { get; set; }
    public int CLII_COD_TIPO_ESTADO_CLIENTE { get; set; }
    public int CLIB_EXCEPCION { get; set; }
    public string CLIV_SITIO_WEB { get; set; } = string.Empty;
    public string CLIV_OBSERVACION { get; set; } = string.Empty;
    public int? CLII_COD_CLIENTE_PADRE { get; set; }
    public int CLIB_CATEGORIA_AUTOMATICA { get; set; }
    public int? CLII_CODIGO_CC { get; set; }
    public int? CLII_CODIGO_CP { get; set; }
    public string CLII_ES_PROVINCIA { get; set; } = string.Empty;
    public int CLII_EST_REGISTRO { get; set; }
    public string CLIV_USUARIO_CREACION { get; set; } = string.Empty;
    public string CLID_FECHA_CREACION { get; set; } = string.Empty;
    public string CLIV_USUARIO_ACTUALIZACION { get; set; } = string.Empty;
    public string CLID_FECHA_ACTUALIZACION { get; set; } = string.Empty;
    public int CLII_NRO_TRABAJADORES { get; set; }
    public int? CLII_COD_CLIENTEORIGEN { get; set; }
    public int? CLII_COD_CLIENTECANAL { get; set; }
    public int num_sedes { get; set; }

    public static ClientCrmSpParameters FromRequest(ClientCrmCreate request)
    {
        return new ClientCrmSpParameters
        {
            CLIV_RAZON_SOCIAL = request.RazonSocial,
            CLIV_NOMBRE_COMERCIAL = request.NombreComercial,
            CLII_COD_TIPO_DOCUMENTO = request.CodigoTipoDocumento,
            CLIV_NUMERO_DOCUMENTO = request.NumeroDocumento,
            CLIV_SIGLAS = request.Siglas,
            CLID_ANIVERSARIO = request.Aniversario,
            CLII_COD_TIPO_SECTOR = request.CodigoTipoSector,
            CLII_COD_TIPO_CLIENTE = request.CodigoTipoCliente,
            CLII_COD_TERRITORIO = request.CodigoTerritorio,
            CLII_COD_TIPO_RUBRO = request.CodigoTipoRubro,
            CLII_COD_TIPO_CATEGORIA = request.CodigoTipoCategoria,
            CLII_COD_TIPO_ESTADO_CLIENTE = request.CodigoTipoEstadoCliente,
            CLIB_EXCEPCION = request.Excepcion,
            CLIV_SITIO_WEB = request.SitioWeb,
            CLIV_OBSERVACION = request.Observacion,
            CLII_COD_CLIENTE_PADRE = request.CodigoClientePadre,
            CLIB_CATEGORIA_AUTOMATICA = request.CategoriaAutomatica,
            CLII_CODIGO_CC = request.CodigoCC,
            CLII_CODIGO_CP = request.CodigoCP,
            CLII_ES_PROVINCIA = request.EsProvincia,
            CLII_EST_REGISTRO = request.EstadoRegistro,
            CLIV_USUARIO_CREACION = request.UsuarioCreacion,
            CLID_FECHA_CREACION = request.FechaCreacion,
            CLIV_USUARIO_ACTUALIZACION = request.UsuarioActualizacion,
            CLID_FECHA_ACTUALIZACION = request.FechaActualizacion,
            CLII_NRO_TRABAJADORES = request.NroTrabajadores,
            CLII_COD_CLIENTEORIGEN = request.CodigoClienteOrigen,
            CLII_COD_CLIENTECANAL = request.CodigoClienteCanal,
            num_sedes = request.NumeroSedes
        };
    }
}
