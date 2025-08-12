using Domain.Entities;
using Domain.RepositoriesInterfaces;
using Infrastructure.Persistence;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Infrastructure.Repositories;

public class TelefonoRepository : ITelefonoRepository
{
    private readonly IDapperWrapper dapperWrapper;

    public TelefonoRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper;
    }

    public async Task<(List<TelefonoListResponseDto> telefonos, int totalRecords)> GetTelefonosByContactoAsync(TelefonoByContactoFilter filter)
    {
        string parametros = $"{filter.idContacto}|{filter.page}|{filter.pageSize}";
        int indice = 60;
        var parameters = new { parametros, indice };
        (IEnumerable<TelefonoListResponseDto> telefonos, IEnumerable<int> countResult) =
            await dapperWrapper.QueryMultipleAsync<TelefonoListResponseDto, int>("usp_contacto", parameters);
        List<TelefonoListResponseDto> telefonoList = telefonos.ToList();
        int totalRecords = countResult.FirstOrDefault();
        return (telefonoList, totalRecords);
    }

    public async Task<OperationResult> CreateTelefonoAsync(TelefonoCreateRequestDto request)
    {
        string parametros = $"{request.numeroTelefono}|{request.idTipoTelefono}|{request.estado}|{request.usuarioCreacion}|{request.idContacto}";
        int indice = 70;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_contacto", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }

    public async Task<OperationResult> DeleteTelefonoAsync(TelefonoDeleteRequestDto request)
    {
        string parametros = $"{request.idTelefono}|{request.usuarioModificacion}";
        int indice = 80;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_contacto", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }
}