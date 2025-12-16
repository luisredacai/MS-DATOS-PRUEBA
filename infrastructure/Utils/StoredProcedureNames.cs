namespace infrastructure.Utils;

public static class StoredProcedureNames
{
    public static class Indexes
    {
        public const int IndexNull = 0;
        public const int Index10 = 10;
        public const int Index20 = 20;
        public const int Index30 = 30;
        public const int Index40 = 40;
        public const int Index50 = 50;
        public const int Index60 = 60;
        public const int Index70 = 70;
        public const int Index80 = 80;
    }
    public static class ClientCrmStore
    {
        public const string SpCreaClienteCrm = "CRM.v_SPI_INSERTAR_CLIENTE";
        public const string SpCreaCorreoClienteCrm = "CRM.v_CRM_INSERTAR_CLIENTE_CORREO";
        public const string SpCreaTelefonoClienteCrm = "CRM.v_SPI_INSERT_TELEFONO_CLIENTE";
        public const string SpCreaMeetingClienteCrm = "CRM.v_SPI_INSERTAR_REUNION";
        public const string SpActualizaClienteCrm = "CRM.v_SPU_ACTUALIZA_CLIENTE";
        public const string SpActualizaClienteMeetingCrm = "crm.v_SPU_ACTUALIZA_REUNION";
        public const string SpActualizaClienteCallCrm = "crm.v_SPU_ACTUALIZA_LLAMADA";
        public const string SpActualizaClienteDireccionCrm = "CRM.v_SPU_ACTUALIZAR_DIRECCION";
        public const string SpCrearClienteDireccionCrm = "CRM.v_CRM_INSERTAR_DIRECCION";
        public const string SpCrearClienteContactoCrm = "CRM.v_SPI_INSERTAR_CONTACTO";
        public const string SpCrearClienteLlamadaCrm = "CRM.v_SPI_INSERTAR_LLAMADAS";
        public const string SpCrearCorreoContactoCrm = "CRM.v_SPI_INSERTAR_CORREO";
        public const string SpCrearTelefonoContactoCrm = "CRM.v_SPI_INSERTAR_TELEFONO";
        public const string SpEliminarCorreoClienteCrm = "CRM.v_ELIMINA_CORREOCLIENTE";
        public const string SpEliminarTelefonoClienteCrm = "CRM.v_ELIMINA_TELEFONOCLIENTE";
        public const string SpGuardarClientePorUsuarioCrm = "CRM.CRM_SP_GUARDAR_CLIENTE_X_USUARIO";
        public const string SpGuardarClienteUsuarioCrm = "CRM.CRM_SP_GUARDAR_CLIENTE_USUARIO";
        public const string SpUpdateEstadoReunionPorClienteCrm = "CRM.CRM_SP_ACTUALIZAR_ESTADO_REUNION_X_CLIENTE";
        public const string SpDeleteReunionClienteCrm = "CRM.CRM_SP_ELIMINAR_REUNION";
        public const string SpDeleteLlamadaClienteCrm = "CRM.CRM_SP_ELIMINAR_LLAMADAS";
        public const string SpDeleteCorreoContactoCrm = "CRM.v_SPI_ELIMINAR_CORREO";
        public const string SpGetCorreoContactoCrm = "CRM.v_OBTENER_CORREOCONTACTO";
        public const string SpDeleteTelefonoContactoCrm = "CRM.v_SPU_CLIENTE_CONTACTO_TELEFONO_ELIMINAR";
        public const string SpDeleteDireccionClienteCrm = "CRM.v_ELIMINA_DIRECCION";
        public const string SpGetCorreoPorIdContactoCrm = "CRM.v_SPL_LISTAR_CORREO";
    }
    public static class ClientStore
    {
        //SP para Cliente
        public const string SpClient = "eq_mdm_bss.usp_cliente";

        //SP para Filtrar Cliente
        public const string SpFilterClient = "eq_mdm_bss.usp_filtrar_cliente";

        //SP para Buscar Cliente por idCliente
        public const string SpClientSearchById = "eq_mdm_bss.usp_cliente_buscar_por_id";

        //SP para Validar Cliente
        public const string SpValidateClient = "eq_mdm_bss.usp_validar_cliente";

        //SP para Listar los Prospecto de cliente
        public const string SpCustomerProspect = "eq_mdm_bss.usp_filtro_cliente_prospecto";

        //SP para actualizar le tipo de cliente
        public const string SpUpdateTipoCliente = "eq_mdm_bss.usp_cliente_actualizar_tipo_cliente";

        //SP para Buscar Info Fiscal
        public const string SpBuscarInfoFiscal = "eq_biz_bss.usp_buscar_info_fiscal";
    }

    public static class AddressStore
    {
        //SP para Direcci�n
        public const string SpAddress = "eq_mdm_bss.usp_direccion";

        //SP para Direcci�n por idCliente
        public const string SpAddressByClientId = "eq_mdm_bss.usp_ls_direccion_por_id_cliente";

        //SP para Direcci�n por id
        public const string SpAddressById = "eq_mdm_bss.usp_listar_direccion_por_id";
    }

    public static class ContactStore
    {
        //SP para Contacto
        public const string SpContact = "eq_mdm_bss.usp_contacto";

        //SP para contacto por idCliente
        public const string SpContactByClientId = "eq_mdm_bss.usp_ls_contacto_por_id_cliente";

        //SP para contacto por id
        public const string SpContactById = "eq_mdm_bss.usp_ls_contacto_por_id";

    }

    public static class PhoneStore
    {
        //Sp para telefono por idContacto
        public const string SpPhoneByContactId = "eq_mdm_bss.usp_ls_telefono_por_id_contacto";
    }

    public static class EmailStore
    {
        //SP para correo por idContacto
        public const string SpEmailByContactId = "eq_mdm_bss.usp_ls_correo_por_id_contacto";
    }
    public static class FactibilityStore
    {
        //SP para correo por idSimulator
        public const string SpFeasibilitiesBySimulatorId = "eq_biz_bss.usp_listar_resultado_simulacion";
        public const string SpFeasibilitiesPending = "eq_biz_bss.usp_listar_detalle_simulacion_pendientes";
        public const string SpCreateFactibility = "eq_biz_bss.usp_insertar_resultado_simulacion";
        public const string SpUpdateTicketFactibility = "eq_biz_bss.usp_actualizar_ticket_opticore";
        public const string SpUpdateFactibilityResponseGpon = "eq_biz_bss.usp_actualizar_respuesta_marcablanca";
        public const string SpUpdateFactibilityResponseOpticore = "eq_biz_bss.usp_actualizar_respuesta_opticore";
        public const string SpCreateForwardingFactibility = "eq_biz_bss.usp_insertar_reenvio_simulacion";
        public const string SpFeasibilitiesForwardingPending = "eq_biz_bss.usp_listar_detalle_simulacion_reenvio";
    }

    public static class ProspectStore
    {
        public const string SpFiltrarCabeceraCargaMasivoProspectos = "eq_biz_bss.usp_filtrar_cabecera_carga_masivo_prospectos";
        public const string SpDetalleMasivoProspectos = "eq_biz_bss.usp_filtrar_detalle_carga_masivo_prospectos";
        public const string SpCambiarEstadoCabeceraCargaMasivoProspectos = "eq_biz_bss.usp_cambiar_estado_cabecera_carga_masivo_prospectos";
        public const string SpRegistroCabeceraCargaMasivoProspectos = "eq_biz_bss.usp_registro_cabecera_carga_masivo_prospectos";
    }

    public static class ProspectosMasivos
    {
        public const string SpMasivoProspecto = "eq_biz_bss.usp_masivo_prospecto";
        public const string SpEstadoCargaMasiva = "eq_tmp_bss.usp_estado_carga_masiva";
        public const string SpArchivoMasivoProspecto = "eq_tmp_bss.usp_archivo_masivo_prospecto";
        public const string SpFiltrarCabeceraCargaMasivoProspecto = "eq_biz_bss.usp_filtrar_cabecera_carga_masivo_prospectos";
        public const string SpFiltrarDetalleCargaMasivoProspecto = "eq_biz_bss.usp_filtrar_detalle_carga_masivo_prospectos";
        public const string SpTempMasivoProspecto = "eq_tmp_bss.usp_masivo_prospecto";
        public const string SpMigrarProspectoCliente = "eq_tmp_bss.usp_migrar_prospecto_a_cliente";
        public const string SpListarMasivoProspecto = "eq_tmp_bss.usp_listar_masivo_prospecto";
        public const string SpConsultarMasivoProspecto = "eq_tmp_bss.usp_consultar_masivo_prospecto";
    }

}