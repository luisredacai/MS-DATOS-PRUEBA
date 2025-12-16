namespace domain.Entities;
public class ClientAddressSpParameters
{
    public static readonly string DIRI_COD_DIRECCION = "@DIRI_COD_DIRECCION";
    public int RCDI_COD_CLIENTE { get; set; }
    public string DIRV_ALIAS { get; set; } = string.Empty;
    public string DIRV_DIRECCION { get; set; } = string.Empty;
    public string DIRC_UBIGEO { get; set; } = string.Empty;
    public decimal? DIRN_LATITUD { get; set; }
    public decimal? DIRN_LONGITUD { get; set; }
    public int? DIRI_COD_TIPO_VIA { get; set; }
    public string DIRV_NOMBRE_VIA { get; set; } = string.Empty;
    public int? DIRI_COD_TIPO_NUM { get; set; }
    public string DIRV_NOMBRE_NUM { get; set; } = string.Empty;
    public int? DIRI_COD_TIPO_NIV { get; set; }
    public string DIRV_NOMBRE_NIV { get; set; } = string.Empty;
    public int? DIRI_COD_TIPO_INM { get; set; }
    public string DIRV_NOMBRE_INM { get; set; } = string.Empty;
    public string DIRV_MANZANA { get; set; } = string.Empty;
    public string DIRV_LOTE { get; set; } = string.Empty;
    public int? DIRI_COD_TIPO_UBI { get; set; }
    public string DIRV_NOMBRE_UBI { get; set; } = string.Empty;
    public int? DIRI_COD_TIPO_SUB_UBI { get; set; }
    public string DIRV_NOMBRE_SUB_UBI { get; set; } = string.Empty;
    public string DIRV_REFERENCIA { get; set; } = string.Empty;
    public string DIRV_SECTOR { get; set; } = string.Empty;
    public string DIRV_ETAPA { get; set; } = string.Empty;
    public string DIRV_COD_TIPO_FUNCION { get; set; } = string.Empty;
    public int? DIRI_COD_TIPO_CLASIF { get; set; }
    public int? DIRI_COD_TIPO_PREDEF { get; set; }
    public int? DIRI_COD_TIPO_ESTADO { get; set; }
    public int DIRI_EST_REGISTRO { get; set; }
    public string DIRV_USUARIO_CREACION { get; set; } = string.Empty;
    public string DIRD_FECHA_CREACION { get; set; } = string.Empty;
    public string DIRV_USUARIO_ACTUALIZACION { get; set; } = string.Empty;
    public string DIRD_FECHA_ACTUALIZACION { get; set; } = string.Empty;
    public int? DIRB_DIRECCION_VENTA_DIRECTA { get; set; }
    public int? DIRI_COD_ANT { get; set; }
    public int? DIRI_CANT_PISOS { get; set; }
    public int? flg_direccion_fiscal_p { get; set; }
    public int? flg_registro_masivo { get; set; }
    public string desc_direccion_fiscal { get; set; } = string.Empty;
    public int? flg_win_infraestructura_p { get; set; }
    public int? num_piso_servicio_p { get; set; }
    public string desc_archivo_p { get; set; } = string.Empty;

    public static ClientAddressSpParameters FromRequest(ClientAddressCreate request)
    {
        return new ClientAddressSpParameters
        {
            RCDI_COD_CLIENTE = request.CodCliente,
            DIRV_ALIAS = request.Alias,
            DIRV_DIRECCION = request.Direccion,
            DIRC_UBIGEO = request.Ubigeo,
            DIRN_LATITUD = request.Latitud,
            DIRN_LONGITUD = request.Longitud,
            DIRI_COD_TIPO_VIA = request.CodTipoVia,
            DIRV_NOMBRE_VIA = request.NombreVia,
            DIRI_COD_TIPO_NUM = request.CodTipoNum,
            DIRV_NOMBRE_NUM = request.NombreNum,
            DIRI_COD_TIPO_NIV = request.CodTipoNiv,
            DIRV_NOMBRE_NIV = request.NombreNiv,
            DIRI_COD_TIPO_INM = request.CodTipoInm,
            DIRV_NOMBRE_INM = request.NombreInm,
            DIRV_MANZANA = request.Manzana,
            DIRV_LOTE = request.Lote,
            DIRI_COD_TIPO_UBI = request.CodTipoUbi,
            DIRV_NOMBRE_UBI = request.NombreUbi,
            DIRI_COD_TIPO_SUB_UBI = request.CodTipoSubUbi,
            DIRV_NOMBRE_SUB_UBI = request.NombreSubUbi,
            DIRV_REFERENCIA = request.Referencia,
            DIRV_SECTOR = request.Sector,
            DIRV_ETAPA = request.Etapa,
            DIRV_COD_TIPO_FUNCION = request.CodTipoFuncion,
            DIRI_COD_TIPO_CLASIF = request.CodTipoClasif,
            DIRI_COD_TIPO_PREDEF = request.CodTipoPredef,
            DIRI_COD_TIPO_ESTADO = request.CodTipoEstado,
            DIRI_EST_REGISTRO = request.EstRegistro,
            DIRV_USUARIO_CREACION = request.UsuarioCreacion,
            DIRD_FECHA_CREACION = request.FechaCreacion,
            DIRV_USUARIO_ACTUALIZACION = request.UsuarioActualizacion,
            DIRD_FECHA_ACTUALIZACION = request.FechaActualizacion,
            DIRB_DIRECCION_VENTA_DIRECTA = request.DireccionVentaDirecta,
            DIRI_COD_ANT = request.CodAnt,
            DIRI_CANT_PISOS = request.CantPisos,
            flg_direccion_fiscal_p = request.FlgDireccionFiscal,
            flg_registro_masivo = request.FlgRegistroMasivo,
            desc_direccion_fiscal = request.DescDireccionFiscal,
            flg_win_infraestructura_p = request.FlgWinInfraestructura,
            num_piso_servicio_p = request.NumPisoServicio,
            desc_archivo_p = request.DescArchivo
        };
    }
}
