using Domain.Entities;
using Domain.RepositoriesInterfaces;
using Infrastructure.Persistence;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly IDapperWrapper dapperWrapper;

    public ClientRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper;
    }

    public async Task<(List<ClientDetail> clients, int totalRecords)> GetClientsListAsync(ClientFilter filter)
    {
        string parametros = $"{filter.numeroDocumento ?? ""}|{filter.razonSocial ?? ""}|{filter.idTerritorio?.ToString() ?? ""}|{filter.idEstadoCliente?.ToString() ?? ""}|{filter.idTipoCliente?.ToString() ?? ""}|{filter.idUsuario?.ToString() ?? ""}|{filter.Page}|{filter.PageSize}";
        int indice = 10;

        var parameters = new
        {
            parametros,
            indice
        };

        (IEnumerable<ClientDetail> clients, IEnumerable<int> countResult) =
            await dapperWrapper.QueryMultipleAsync<ClientDetail, int>("usp_cliente", parameters);

        List<ClientDetail> clientList = clients.ToList();
        int totalRecords = countResult.FirstOrDefault();

        return (clientList, totalRecords);
    }

    public async Task<ClientDetail?> GetClientByNumeroDocumentoAsync(string numeroDocumento)
    {
        string parametros = numeroDocumento;
        int indice = 20;
        var parameters = new { parametros, indice };
        IEnumerable<ClientDetail> result = await dapperWrapper.QueryAsync<ClientDetail>("usp_cliente", parameters);
        return result.FirstOrDefault();
    }

    public async Task<OperationResult> CreateClientAsync(Client client)
    {
        string parametros = $"{client.idTipoDocumento}|{client.numeroDocumento}|{client.razonSocial}|{client.nombreComercial}|{client.idTipoCliente}|{client.idSector}|{client.idTerritorio}|{client.idCategoria}|{client.idEstadoCliente}|{client.idGrupoEconomico}|{client.usuarioCreacion}";
        int indice = 30;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_cliente", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }

    public Task<Client?> GetClientByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<OperationResult> UpdateClientAsync(Client client)
    {
        // Orden exacto requerido por el SP para update
        string parametros = $"{client.idCliente}|{client.idTipoDocumento}|{client.numeroDocumento}|{client.razonSocial}|{client.nombreComercial}|{client.idTipoCliente}|{client.idSector}|{client.idTerritorio}|{client.idCategoria}|{client.idEstadoCliente}|{client.idGrupoEconomico}|{client.usuarioModificacion}";
        int indice = 40;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_cliente", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }

    public Task<bool> DeleteClientAsync(int id, int usuarioModificacion)
    {
        throw new NotImplementedException();
    }

    public async Task<ClientValidationResponseDto?> ValidateClientByNumeroDocumentoAsync(string numeroDocumento)
    {
        string parametros = numeroDocumento;
        int indice = 50;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<ClientValidationResponseDto>("usp_cliente", parameters);
        return result.FirstOrDefault();
    }

    public async Task<OperationResult> UpdatePotentialClientAsync(int idEstadoCliente, int usuarioModificacion, string numeroDocumento)
    {
        string parametros = $"{numeroDocumento}|{idEstadoCliente}|{usuarioModificacion}";
        int indice = 60;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_cliente", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }
}
