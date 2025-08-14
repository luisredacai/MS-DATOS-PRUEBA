using System.Threading.Tasks;
using System.Collections.Generic;
using Domain.Entities;

namespace Domain.RepositoriesInterfaces;

public interface IClientRepository
{
    Task<(List<ClientDetail> clients, int totalRecords)> GetClientsListAsync(ClientFilter filter);
    Task<OperationResult> CreateClientAsync(Client client);
    Task<OperationResult> UpdateClientAsync(Client client);
    Task<ClientDetail?> GetClientByNumeroDocumentoAsync(string numeroDocumento);
    Task<ClientValidation?> ValidateClientByNumeroDocumentoAsync(string numeroDocumento);
    Task<OperationResult> UpdatePotentialClientAsync(int idEstadoCliente, int usuarioModificacion, string numeroDocumento);
}
