using domain.Entities;

namespace domain.Common;

public static class OperationMessages
{
    private static readonly Dictionary<int, string> ErrorMessages = new()
    {
        { 0, "Error desconocido" },
        { 1, "Operaci�n exitosa" },
        { -1, "Error en la base de datos" },
        { -2, "Registro no encontrado" },
        { -3, "Error de validaci�n" },
        { -4, "Error de autenticaci�n" },
        { -5, "Error de autorizaci�n" },
        { -6, "Error de conexi�n" },
        { -7, "Error en el servicio" }
    };

    public static class RepositoryErrors
    {
        // Tel�fonos
        public static readonly string GetPhones = "Error al obtener los tel�fonos del contacto";
        public static readonly string CreatePhone = "Error al crear el tel�fono";
        public static readonly string DeletePhone = "Error al eliminar el tel�fono";

        // Direcciones
        public static readonly string GetAddresses = "Error al obtener las direcciones";
        public static readonly string CreateAddress = "Error al crear la direcci�n";
        public static readonly string UpdateAddress = "Error al actualizar la direcci�n";
        public static readonly string DeleteAddress = "Error al eliminar la direcci�n";

        // Correos
        public static readonly string GetEmails = "Error al obtener los correos";
        public static readonly string CreateEmail = "Error al crear el correo";
        public static readonly string DeleteEmail = "Error al eliminar el correo";

        // Contactos
        public static readonly string GetContacts = "Error al obtener los contactos";
        public static readonly string GetContact = "Error al obtener el contacto";
        public static readonly string CreateContact = "Error al crear el contacto";
        public static readonly string UpdateContact = "Error al actualizar el contacto";
        public static readonly string DeleteContact = "Error al eliminar el contacto";
        public static readonly string UpdateContactAuthorized = "Error al actualizar la autorizaci�n del contacto";

        // Clientes
        public static readonly string GetClients = "Error al obtener los clientes";
        public static readonly string GetClient = "Error al obtener el cliente";
        public static readonly string CreateClient = "Error al crear el cliente";
        public static readonly string UpdateClient = "Error al actualizar el cliente";
        public static readonly string ValidateClient = "Error al validar el cliente";
        public static readonly string UpdatePotentialClient = "Error al actualizar el cliente potencial";

        // Factibilidades
        public static readonly string GetFeasibilites = "Error al obtener las factibilidades";
        public static readonly string CreateFactibility = "Error al crear la factibilidad";
        public static readonly string UpdateFactibility = "Error al actualizar la factibilidad";

        public static readonly string ProspectoTempMasivo = "Error al procesar el prospecto masivo temporal";
        public static readonly string ProspectoTempMasivoMigrar = "Error al migrar el/los prospecto masivo temporal a cliente";
        public static readonly string ProspectoTempMasivoConsultar = "Error al consultar el prospecto masivo temporal";
        public static readonly string ProspectoTempMasivoDelete = "Error al eliminar el prospecto masivo temporal";

        public static readonly string UpdateEstadoReunionPorCliente = "Error al actualizar la reunion del cliente";
        public static readonly string GuardarClientePorUsuario = "Error al asignar Vendedor/Postventa al cliente";
        public static readonly string GuardarClienteUsuario = "Error al asignar Vendedor/Postventa al cliente";
        public static readonly string DeleteReunionCliente = "Error al eliminar la reunion del Cliente";
        public static readonly string DeleteLlamadaCliente = "Error al eliminar la llamada al Cliente";
        public static readonly string DeleteCorreoContacto = "Error al eliminar el correo del contacto";
        public static readonly string GetCorreoContacto = "Error al obtener el correo del contacto";
        public static readonly string DeleteTelefonoContacto = "Error al eliminar el telefono del contacto";
        public static readonly string DeleteDireccionCliente = "Error al eliminar la direccion del cliente";
        public static readonly string GetCorreoPorIdContacto = "Error al obtener el correo del contacto";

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