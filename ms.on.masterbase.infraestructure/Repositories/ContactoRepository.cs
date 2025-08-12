using Domain.Entities;
using Domain.RepositoriesInterfaces;
using Infrastructure.Persistence;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Infrastructure.Repositories;

public class ContactoRepository : IContactoRepository
{
    private readonly IDapperWrapper dapperWrapper;

    public ContactoRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper;
    }

    public async Task<(List<ContactoListResponseDto> contactos, int totalRecords)> GetContactosListAsync(ContactoFilter filter)
    {
        string parametros = $"{filter.numeroDocumento}|{filter.page}|{filter.pageSize}";
        int indice = 10;
        var parameters = new { parametros, indice };
        (IEnumerable<ContactoListResponseDto> contactos, IEnumerable<int> countResult) =
            await dapperWrapper.QueryMultipleAsync<ContactoListResponseDto, int>("usp_contacto", parameters);
        List<ContactoListResponseDto> contactoList = contactos.ToList();
        int totalRecords = countResult.FirstOrDefault();
        return (contactoList, totalRecords);
    }

    public async Task<(List<ContactoByIdListResponseDto> contactos, int totalRecords)> GetContactosByIdAsync(ContactoByIdFilter filter)
    {
        string parametros = $"{filter.idContacto}|{filter.page}|{filter.pageSize}";
        int indice = 20;
        var parameters = new { parametros, indice };
        (IEnumerable<ContactoByIdListResponseDto> contactos, IEnumerable<int> countResult) =
            await dapperWrapper.QueryMultipleAsync<ContactoByIdListResponseDto, int>("usp_contacto", parameters);
        List<ContactoByIdListResponseDto> contactoList = contactos.ToList();
        int totalRecords = countResult.FirstOrDefault();
        return (contactoList, totalRecords);
    }

    public async Task<OperationResult> CreateContactoAsync(ContactoCreateRequestDto request)
    {
        string parametros = $"{request.idTipoContacto}|{request.idTipoCargo}|{request.idTipoDocumento}|{request.numeroDocumento}|{request.primerNombre}|{request.segundoNombre}|{request.apellidoPaterno}|{request.apellidoMaterno}|{request.fechaNacimiento:yyyy-MM-dd}|{request.esAutorizado}|{request.usuarioCreacion}|{request.idCliente}|{request.estado}";
        int indice = 30;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_contacto", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }

    public async Task<OperationResult> UpdateContactoAsync(ContactoUpdateRequestDto request)
    {
        string parametros = $"{request.idContacto}|{request.idTipoContacto}|{request.idTipoCargo}|{request.idTipoDocumento}|{request.numeroDocumento}|{request.primerNombre}|{request.segundoNombre}|{request.apellidoPaterno}|{request.apellidoMaterno}|{request.fechaNacimiento:yyyy-MM-dd}|{request.esAutorizado}|{request.usuarioModificacion}";
        int indice = 40;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_contacto", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }

    public async Task<OperationResult> DeleteContactoAsync(ContactoDeleteRequestDto request)
    {
        string parametros = $"{request.idContacto}|{request.usuarioModificacion}";
        int indice = 50;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_contacto", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }

    public async Task<OperationResult> UpdateContactoAutorizadoAsync(ContactoAutorizadoRequestDto request)
    {
        string parametros = $"{request.idContacto}|{request.esAutorizado}|{request.usuarioModificacion}";
        int indice = 120;
        var parameters = new { parametros, indice };
        var result = await dapperWrapper.QueryAsync<OperationResult>("usp_contacto", parameters);
        return result.FirstOrDefault() ?? new OperationResult { cod_resultado = 0, des_resultado = "Error desconocido" };
    }
}