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
    public static class ClientIntranetStore
    {
        public static readonly string FnActualizarComercialPostventaCliente = "public.crm_actualizar_usuario_cliente";
        public static readonly string FnActualizarMantenerCliente = "public.crm_mantener_cliente";
        public static readonly string FnActualizarMantenerDireccion = "public.crm_mantener_direccion";
        public static readonly string FnActualizarMantenerContacto = "public.crm_mantener_contacto";
        public static readonly string FnInsertarProductoCrm = "public.sp_insertar_producto_crm";
        public static readonly string FnGetCliente = "CRM.v_SPL_INTRANET_CLIENTE";
        public static readonly string FnGetDireccion = "CRM.v_SPL_DIRECCION_INTRANET";
    }

}
