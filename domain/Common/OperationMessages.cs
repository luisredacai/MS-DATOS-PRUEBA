namespace domain.Common;

public static class OperationMessages
{
    private static readonly Dictionary<int, string> ErrorMessages = new()
    {
        { 0, "Error desconocido" },
        { 1, "Operación exitosa" },
        { -1, "Error en la base de datos" },
        { -2, "Registro no encontrado" },
        { -3, "Error de validación" },
        { -4, "Error de autenticación" },
        { -5, "Error de autorización" },
        { -6, "Error de conexión" },
        { -7, "Error en el servicio" }
    };

    public static class RepositoryErrors
    {
        // Teléfonos
        public const string GetPhones = "Error al obtener los teléfonos del contacto";
        public const string CreatePhone = "Error al crear el teléfono";
        public const string DeletePhone = "Error al eliminar el teléfono";

        // Direcciones
        public const string GetAddresses = "Error al obtener las direcciones";
        public const string CreateAddress = "Error al crear la dirección";
        public const string UpdateAddress = "Error al actualizar la dirección";
        public const string DeleteAddress = "Error al eliminar la dirección";

        // Correos
        public const string GetEmails = "Error al obtener los correos";
        public const string CreateEmail = "Error al crear el correo";
        public const string DeleteEmail = "Error al eliminar el correo";

        // Contactos
        public const string GetContacts = "Error al obtener los contactos";
        public const string GetContact = "Error al obtener el contacto";
        public const string CreateContact = "Error al crear el contacto";
        public const string UpdateContact = "Error al actualizar el contacto";
        public const string DeleteContact = "Error al eliminar el contacto";
        public const string UpdateContactAuthorized = "Error al actualizar la autorización del contacto";

        // Clientes
        public const string GetClients = "Error al obtener los clientes";
        public const string GetClient = "Error al obtener el cliente";
        public const string CreateClient = "Error al crear el cliente";
        public const string UpdateClient = "Error al actualizar el cliente";
        public const string ValidateClient = "Error al validar el cliente";
        public const string UpdatePotentialClient = "Error al actualizar el cliente potencial";

        // Factibilidades
        public const string GetFeasibilites = "Error al obtener las factibilidades";
        public const string CreateFactibility = "Error al crear la factibilidad";
        public const string UpdateFactibility = "Error al actualizar la factibilidad";

        public const string ProspectoTempMasivo = "Error al procesar el prospecto masivo temporal";
        public const string ProspectoTempMasivoMigrar = "Error al migrar el/los prospecto masivo temporal a cliente";
        public const string ProspectoTempMasivoConsultar = "Error al consultar el prospecto masivo temporal";
        public const string ProspectoTempMasivoDelete = "Error al eliminar el prospecto masivo temporal";

        public const string UpdateEstadoReunionPorCliente = "Error al actualizar la reunion del cliente";
        public const string GuardarClientePorUsuario = "Error al asignar Vendedor/Postventa al cliente";
        public const string GuardarClienteUsuario = "Error al asignar Vendedor/Postventa al cliente";
        public const string DeleteReunionCliente = "Error al eliminar la reunion del Cliente";
        public const string DeleteLlamadaCliente = "Error al eliminar la llamada al Cliente";
        public const string DeleteCorreoContacto = "Error al eliminar el correo del contacto";
        public const string GetCorreoContacto = "Error al obtener el correo del contacto";
        public const string DeleteTelefonoContacto = "Error al eliminar el telefono del contacto";
        public const string DeleteDireccionCliente = "Error al eliminar la direccion del cliente";
        public const string GetCorreoPorIdContacto = "Error al obtener el correo del contacto";




    }

    public static OperationResult GetOperationResult(int code)
    {
        return new OperationResult
        {
            CodResultado = code,
            DesResultado = ErrorMessages.TryGetValue(code, out string? message) 
                ? message 
                : ErrorMessages[0]
        };
    }

    public static OperationResult DefaultError => GetOperationResult(0);
    public static OperationResult Success => GetOperationResult(1);
    public static OperationResult DatabaseError => GetOperationResult(-1);
    public static OperationResult NotFound => GetOperationResult(-2);
    public static OperationResult ValidationError => GetOperationResult(-3);
    public static OperationResult AuthenticationError => GetOperationResult(-4);
    public static OperationResult AuthorizationError => GetOperationResult(-5);
    public static OperationResult ConnectionError => GetOperationResult(-6);
    public static OperationResult ServiceError => GetOperationResult(-7);
}