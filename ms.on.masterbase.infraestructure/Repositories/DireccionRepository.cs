using Domain.Entities;
using Domain.RepositoriesInterfaces;
using Infrastructure.Persistence;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Infrastructure.Repositories;

public class DireccionRepository : IDireccionRepository
{
    private readonly IDapperWrapper dapperWrapper;

    public DireccionRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper;
    }

    public async Task<(List<DireccionListResponseDto> direcciones, int totalRecords)> GetDireccionesListAsync(DireccionFilter filter)
    {
        string parametros = $"{filter.numeroDocumento}|{filter.page}|{filter.pageSize}";
        int indice = 10;
        var parameters = new { parametros, indice };
        (IEnumerable<DireccionListResponseDto> direcciones, IEnumerable<int> countResult) =
            await dapperWrapper.QueryMultipleAsync<DireccionListResponseDto, int>("usp_direccion", parameters);
        List<DireccionListResponseDto> direccionList = direcciones.ToList();
        int totalRecords = countResult.FirstOrDefault();
        return (direccionList, totalRecords);
    }

    public async Task<(List<DireccionByIdListResponseDto> direcciones, int totalRecords)> GetDireccionesByIdAsync(DireccionByIdFilter filter)
    {
        string parametros = $"{filter.idDireccion}|{filter.page}|{filter.pageSize}";
        int indice = 20;
        var parameters = new { parametros, indice };
        (IEnumerable<DireccionByIdListResponseDto> direcciones, IEnumerable<int> countResult) =
            await dapperWrapper.QueryMultipleAsync<DireccionByIdListResponseDto, int>("usp_direccion", parameters);
        List<DireccionByIdListResponseDto> direccionList = direcciones.ToList();
        int totalRecords = countResult.FirstOrDefault();
        return (direccionList, totalRecords);
    }

    public async Task<OperationResult> CreateDireccionAsync(DireccionCreateRequestDto request)
    {
        string parametros = $"{request.idTipoDireccion}|{request.idTipoVia}|{request.nombreVia}|{request.numeroVia}|{request.piso}|{request.numeroDpto}|{request.manzana}|{request.lote}|{request.idUbigeo}|{request.referencia}|{request.latitud}|{request.longitud}|{request.estado}|{request.usuarioCreacion}|{request.idCliente}|{request.estadoDetalle}";
        int indice = 30;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_direccion", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }

    public async Task<OperationResult> UpdateDireccionAsync(DireccionUpdateRequestDto request)
    {
        string parametros = $"{request.idDireccion}|{request.idTipoDireccion}|{request.idTipoVia}|{request.nombreVia}|{request.numeroVia}|{request.piso}|{request.numeroDpto}|{request.manzana}|{request.lote}|{request.idUbigeo}|{request.referencia}|{request.latitud}|{request.longitud}|{request.estado}|{request.usuarioModificacion}";
        int indice = 40;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_direccion", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }

    public async Task<OperationResult> DeleteDireccionAsync(DireccionDeleteRequestDto request)
    {
        string parametros = $"{request.idDireccion}|{request.usuarioModificacion}";
        int indice = 50;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_direccion", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }
}
