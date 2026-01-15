using System;

namespace domain.Entities;

public class DireccionConsult
{
    public int? CodDireccion { get; set; }
}

public class DireccionGetRespuesta
{
    public int? DIRI_COD_ANT { get; set; }
    public int RCDI_COD_DIRECCION { get; set; }
    public int? CLII_CODIGO_CP { get; set; }

    public string DIRV_DIRECCION { get; set; } = string.Empty;
    public string? DIRV_REFERENCIA { get; set; }
    public string? DIRC_UBIGEO { get; set; }

    public decimal? DIRN_LATITUD { get; set; }
    public decimal? DIRN_LONGITUD { get; set; }

    public string? DIRV_COD_TIPO_FUNCION { get; set; }
    public string FISCAL { get; set; } = string.Empty;

    public string? TIPO_VIA_CORTO { get; set; }
    public string? DIRV_NOMBRE_VIA { get; set; }

    public string? TIPV_NUMERO_EQUIV { get; set; }
    public string? DIRV_NOMBRE_NUM { get; set; }

    public string? DIRV_ALIAS { get; set; }

    public string flg_win_infraestructura { get; set; }
    public int num_piso_servicio { get; set; }
}
