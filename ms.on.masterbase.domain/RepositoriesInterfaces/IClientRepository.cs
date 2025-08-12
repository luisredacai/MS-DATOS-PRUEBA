using System.Threading.Tasks;
using System.Collections.Generic;
using Domain.Entities;

namespace Domain.RepositoriesInterfaces;

public interface IClientRepository
{
    Task<(List<ClientDetail> clients, int totalRecords)> GetClientsListAsync(ClientFilter filter);
    Task<Client?> GetClientByIdAsync(int id);
    Task<OperationResult> CreateClientAsync(Client client);
    Task<OperationResult> UpdateClientAsync(Client client);
    Task<bool> DeleteClientAsync(int id, int usuarioModificacion);
    Task<ClientDetail?> GetClientByNumeroDocumentoAsync(string numeroDocumento);
    Task<ClientValidationResponseDto?> ValidateClientByNumeroDocumentoAsync(string numeroDocumento);
    Task<OperationResult> UpdatePotentialClientAsync(int idEstadoCliente, int usuarioModificacion, string numeroDocumento);
}
