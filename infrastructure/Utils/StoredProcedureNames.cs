namespace infrastructure.Utils;

public static class StoredProcedureNames
{
    public static class Indexes
    {
        public static readonly int IndexNull;
        public static readonly int Index10 = 10;
        public static readonly int Index20 = 20;
        public static readonly int Index30 = 30;
        public static readonly int Index40 = 40;
        public static readonly int Index50 = 50;
        public static readonly int Index60 = 60;
        public static readonly int Index70 = 70;
        public static readonly int Index80 = 80;
    }
    public static class ClientCrmStore
    {
        public static readonly string SpCreaClienteCrm = "CRM.v_SPI_INSERTAR_CLIENTE";
        public static readonly string SpCreaCorreoClienteCrm = "CRM.v_CRM_INSERTAR_CLIENTE_CORREO";
        public static readonly string SpCreaTelefonoClienteCrm = "CRM.v_SPI_INSERT_TELEFONO_CLIENTE";
        public static readonly string SpCreaMeetingClienteCrm = "CRM.v_SPI_INSERTAR_REUNION";
        public static readonly string SpActualizaClienteCrm = "CRM.v_SPU_ACTUALIZA_CLIENTE";
        public static readonly string SpActualizaClienteMeetingCrm = "crm.v_SPU_ACTUALIZA_REUNION";
        public static readonly string SpActualizaClienteCallCrm = "crm.v_SPU_ACTUALIZA_LLAMADA";
        public static readonly string SpActualizaClienteDireccionCrm = "CRM.v_SPU_ACTUALIZAR_DIRECCION";
        public static readonly string SpCrearClienteDireccionCrm = "CRM.v_CRM_INSERTAR_DIRECCION";
        public static readonly string SpCrearClienteContactoCrm = "CRM.v_SPI_INSERTAR_CONTACTO";
        public static readonly string SpCrearClienteLlamadaCrm = "CRM.v_SPI_INSERTAR_LLAMADAS";
        public static readonly string SpCrearCorreoContactoCrm = "CRM.v_SPI_INSERTAR_CORREO";
        public static readonly string SpCrearTelefonoContactoCrm = "CRM.v_SPI_INSERTAR_TELEFONO";
        public static readonly string SpEliminarCorreoClienteCrm = "CRM.v_ELIMINA_CORREOCLIENTE";
        public static readonly string SpEliminarTelefonoClienteCrm = "CRM.v_ELIMINA_TELEFONOCLIENTE";
        public static readonly string SpGuardarClientePorUsuarioCrm = "CRM.CRM_SP_GUARDAR_CLIENTE_X_USUARIO";
        public static readonly string SpGuardarClienteUsuarioCrm = "CRM.CRM_SP_GUARDAR_CLIENTE_USUARIO";
        public static readonly string SpUpdateEstadoReunionPorClienteCrm = "CRM.CRM_SP_ACTUALIZAR_ESTADO_REUNION_X_CLIENTE";
        public static readonly string SpDeleteReunionClienteCrm = "CRM.CRM_SP_ELIMINAR_REUNION";
        public static readonly string SpDeleteLlamadaClienteCrm = "CRM.CRM_SP_ELIMINAR_LLAMADAS";
        public static readonly string SpDeleteCorreoContactoCrm = "CRM.v_SPI_ELIMINAR_CORREO";
        public static readonly string SpGetCorreoContactoCrm = "CRM.v_OBTENER_CORREOCONTACTO";
        public static readonly string SpDeleteTelefonoContactoCrm = "CRM.v_SPU_CLIENTE_CONTACTO_TELEFONO_ELIMINAR";
        public static readonly string SpDeleteDireccionClienteCrm = "CRM.v_ELIMINA_DIRECCION";
        public static readonly string SpGetCorreoPorIdContactoCrm = "CRM.v_SPL_LISTAR_CORREO";


    }
    public static class ClientIntranetStore
    {
        public static readonly string FnActualizarComercialPostventaCliente = "public.crm_actualizar_usuario_cliente";
        public static readonly string FnActualizarMantenerCliente = "public.crm_mantener_cliente";
        public static readonly string FnActualizarMantenerDireccion = "public.crm_mantener_direccion";
        public static readonly string FnActualizarMantenerContacto = "public.crm_mantener_contacto";
        public static readonly string FnInsertarProductoCrm = "public.sp_insertar_producto_crm";
    }

    public static class ClientStore
    {
        //SP para Cliente
        public static readonly string SpClient = "eq_mdm_bss.usp_cliente";

        //SP para Filtrar Cliente
        public static readonly string SpFilterClient = "eq_mdm_bss.usp_filtrar_cliente";

        //SP para Buscar Cliente por idCliente
        public static readonly string SpClientSearchById = "eq_mdm_bss.usp_cliente_buscar_por_id";

        //SP para Validar Cliente
        public static readonly string SpValidateClient = "eq_mdm_bss.usp_validar_cliente";

        //SP para Listar los Prospecto de cliente
        public static readonly string SpCustomerProspect = "eq_mdm_bss.usp_filtro_cliente_prospecto";

        //SP para actualizar le tipo de cliente
        public static readonly string SpUpdateTipoCliente = "eq_mdm_bss.usp_cliente_actualizar_tipo_cliente";

        //SP para Buscar Info Fiscal
        public static readonly string SpBuscarInfoFiscal = "eq_biz_bss.usp_buscar_info_fiscal";
    }

    public static class AddressStore
    {
        //SP para Direcci�n
        public static readonly string SpAddress = "eq_mdm_bss.usp_direccion";

        //SP para Direcci�n por idCliente
        public static readonly string SpAddressByClientId = "eq_mdm_bss.usp_ls_direccion_por_id_cliente";

        //SP para Direcci�n por id
        public static readonly string SpAddressById = "eq_mdm_bss.usp_listar_direccion_por_id";
    }

    public static class ContactStore
    {
        //SP para Contacto
        public static readonly string SpContact = "eq_mdm_bss.usp_contacto";

        //SP para contacto por idCliente
        public static readonly string SpContactByClientId = "eq_mdm_bss.usp_ls_contacto_por_id_cliente";

        //SP para contacto por id
        public static readonly string SpContactById = "eq_mdm_bss.usp_ls_contacto_por_id";

    }

    public static class PhoneStore
    {
        //Sp para telefono por idContacto
        public static readonly string SpPhoneByContactId = "eq_mdm_bss.usp_ls_telefono_por_id_contacto";
    }

    public static class EmailStore
    {
        //SP para correo por idContacto
        public static readonly string SpEmailByContactId = "eq_mdm_bss.usp_ls_correo_por_id_contacto";
    }
    public static class FactibilityStore
    {
        //SP para correo por idSimulator
        public static readonly string SpFeasibilitiesBySimulatorId = "eq_biz_bss.usp_listar_resultado_simulacion";
        public static readonly string SpFeasibilitiesPending = "eq_biz_bss.usp_listar_detalle_simulacion_pendientes";
        public static readonly string SpCreateFactibility = "eq_biz_bss.usp_insertar_resultado_simulacion";
        public static readonly string SpUpdateTicketFactibility = "eq_biz_bss.usp_actualizar_ticket_opticore";
        public static readonly string SpUpdateFactibilityResponseGpon = "eq_biz_bss.usp_actualizar_respuesta_marcablanca";
        public static readonly string SpUpdateFactibilityResponseOpticore = "eq_biz_bss.usp_actualizar_respuesta_opticore";
        public static readonly string SpCreateForwardingFactibility = "eq_biz_bss.usp_insertar_reenvio_simulacion";
        public static readonly string SpFeasibilitiesForwardingPending = "eq_biz_bss.usp_listar_detalle_simulacion_reenvio";
    }

    public static class ProspectStore
    {
        public static readonly string SpFiltrarCabeceraCargaMasivoProspectos = "eq_biz_bss.usp_filtrar_cabecera_carga_masivo_prospectos";
        public static readonly string SpDetalleMasivoProspectos = "eq_biz_bss.usp_filtrar_detalle_carga_masivo_prospectos";
        public static readonly string SpCambiarEstadoCabeceraCargaMasivoProspectos = "eq_biz_bss.usp_cambiar_estado_cabecera_carga_masivo_prospectos";
        public static readonly string SpRegistroCabeceraCargaMasivoProspectos = "eq_biz_bss.usp_registro_cabecera_carga_masivo_prospectos";
    }

    public static class ProspectosMasivos
    {
        public static readonly string SpMasivoProspecto = "eq_biz_bss.usp_masivo_prospecto";
        public static readonly string SpEstadoCargaMasiva = "eq_tmp_bss.usp_estado_carga_masiva";
        public static readonly string SpArchivoMasivoProspecto = "eq_tmp_bss.usp_archivo_masivo_prospecto";
        public static readonly string SpFiltrarCabeceraCargaMasivoProspecto = "eq_biz_bss.usp_filtrar_cabecera_carga_masivo_prospectos";
        public static readonly string SpFiltrarDetalleCargaMasivoProspecto = "eq_biz_bss.usp_filtrar_detalle_carga_masivo_prospectos";
        public static readonly string SpTempMasivoProspecto = "eq_tmp_bss.usp_masivo_prospecto";
        public static readonly string SpMigrarProspectoCliente = "eq_tmp_bss.usp_migrar_prospecto_a_cliente";
        public static readonly string SpListarMasivoProspecto = "eq_tmp_bss.usp_listar_masivo_prospecto";
        public static readonly string SpConsultarMasivoProspecto = "eq_tmp_bss.usp_consultar_masivo_prospecto";
    }

}
