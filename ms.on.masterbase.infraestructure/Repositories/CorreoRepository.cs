using Domain.Entities;
using Domain.RepositoriesInterfaces;
using Infrastructure.Persistence;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Infrastructure.Repositories;

public class CorreoRepository : ICorreoRepository
{
    private readonly IDapperWrapper dapperWrapper;

    public CorreoRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper;
    }

    public async Task<(List<CorreoListResponseDto> correos, int totalRecords)> GetCorreosByContactoAsync(CorreoByContactoFilter filter)
    {
        string parametros = $"{filter.idContacto}|{filter.page}|{filter.pageSize}";
        int indice = 90;
        var parameters = new { parametros, indice };
        (IEnumerable<CorreoListResponseDto> correos, IEnumerable<int> countResult) =
            await dapperWrapper.QueryMultipleAsync<CorreoListResponseDto, int>("usp_contacto", parameters);
        List<CorreoListResponseDto> correoList = correos.ToList();
        int totalRecords = countResult.FirstOrDefault();
        return (correoList, totalRecords);
    }

    public async Task<OperationResult> CreateCorreoAsync(CorreoCreateRequestDto request)
    {
        string parametros = $"{request.direccionCorreo}|{request.idTipoCorreo}|{request.estado}|{request.usuarioCreacion}|{request.idContacto}";
        int indice = 100;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_contacto", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }

    public async Task<OperationResult> DeleteCorreoAsync(CorreoDeleteRequestDto request)
    {
        string parametros = $"{request.idCorreo}|{request.usuarioModificacion}";
        int indice = 110;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_contacto", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }
}