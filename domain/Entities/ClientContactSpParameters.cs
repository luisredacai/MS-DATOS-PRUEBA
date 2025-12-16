namespace domain.Entities;
public class ClientContactSpParameters
{
    public static readonly string RCCI_COD_CONTACTO = "@RCCI_COD_CONTACTO";
    public int CONI_COD_TIPO_SALUDO { get; set; }
    public int RCCI_COD_CLIENTE { get; set; }
    public string RCCV_COD_TIPO_CONTACTO { get; set; } = string.Empty;
    public string RCCV_CARGO { get; set; } = string.Empty;
    public int? RCCB_REP_LEGAL { get; set; }
    public string CONV_NOMBRES { get; set; } = string.Empty;
    public string CONV_APELLIDOS { get; set; } = string.Empty;
    public string CONV_NUMERO_DOCUMENTO { get; set; } = string.Empty;
    public int CONI_COD_TIPO_DOCUMENTO { get; set; }
    public string? COND_FECHA_NACIMIENTO { get; set; }
    public int? CONB_NO_LLAMAR { get; set; }
    public string CONV_OBSERVACION { get; set; } = string.Empty;
    public int? CONTI_COD_INTRANET { get; set; }
    public int CONI_EST_REGISTRO { get; set; }
    public string CONV_USUARIO_CREACION { get; set; } = string.Empty;
    public string COND_FECHA_CREACION { get; set; } = string.Empty;
    public string CONV_USUARIO_ACTUALIZACION { get; set; } = string.Empty;
    public string COND_FECHA_ACTUALIZACION { get; set; } = string.Empty;
    public int? flg_registro_masivo { get; set; }
    public int? flg_ver_portal { get; set; }
    public int? cod_tipo_cargo { get; set; }
    public string desc_numero_partida { get; set; } = string.Empty;
    public string desc_numero_asiento { get; set; } = string.Empty;
    public string desc_apellido_paterno { get; set; } = string.Empty;
    public string desc_apellido_materno { get; set; } = string.Empty;
    public string desc_perfil_linkedin { get; set; } = string.Empty;

    public static ClientContactSpParameters FromRequest(ClientContactCrmCreate request)
    {
        return new ClientContactSpParameters
        {
            CONI_COD_TIPO_SALUDO = request.CodTipoSaludo,
            RCCI_COD_CLIENTE = request.CodCliente,
            RCCV_COD_TIPO_CONTACTO = request.CodTipoContacto,
            RCCV_CARGO = request.Cargo,
            RCCB_REP_LEGAL = request.RepresentanteLegal,
            CONV_NOMBRES = request.Nombres,
            CONV_APELLIDOS = request.Apellidos,
            CONV_NUMERO_DOCUMENTO = request.NumeroDocumento,
            CONI_COD_TIPO_DOCUMENTO = request.CodTipoDocumento,
            COND_FECHA_NACIMIENTO = request.FechaNacimiento,
            CONB_NO_LLAMAR = request.NoLlamar,
            CONV_OBSERVACION = request.Observacion,
            CONTI_COD_INTRANET = request.CodIntranet,
            CONI_EST_REGISTRO = request.EstRegistro,
            CONV_USUARIO_CREACION = request.UsuarioCreacion,
            COND_FECHA_CREACION = request.FechaCreacion,
            CONV_USUARIO_ACTUALIZACION = request.UsuarioActualizacion,
            COND_FECHA_ACTUALIZACION = request.FechaActualizacion,
            flg_registro_masivo = request.FlgRegistroMasivo,
            flg_ver_portal = request.FlgVerPortal,
            cod_tipo_cargo = request.CodTipoCargo,
            desc_numero_partida = request.DescNumeroPartida,
            desc_numero_asiento = request.DescNumeroAsiento,
            desc_apellido_paterno = request.DescApellidoPaterno,
            desc_apellido_materno = request.DescApellidoMaterno,
            desc_perfil_linkedin = request.DescPerfilLinkedin
        };
    }
}
