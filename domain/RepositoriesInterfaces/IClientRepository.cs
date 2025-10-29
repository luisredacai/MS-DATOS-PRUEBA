using System.Threading.Tasks;
using System.Collections.Generic;
using domain.Entities;

namespace domain.RepositoriesInterfaces;

public interface IClientRepository
{
    Task<(IEnumerable<ClientDetail> clients, int totalRecords)> GetClientsListAsync(ClientFilter filter);
    Task<OperationResult> CreateClientAsync(Client client);
    Task<OperationResult> UpdateClientAsync(Client client);
    Task<ClientDetail?> GetClientByIdAsync(ClientFilter filter);
    Task<ClientValidation?> ValidateClientByNumeroDocumentoAsync(string numeroDocumento);
    Task<OperationResult> UpdatePotentialClientAsync(int idEstadoCliente, int usuarioModificacion, string numeroDocumento);
}
