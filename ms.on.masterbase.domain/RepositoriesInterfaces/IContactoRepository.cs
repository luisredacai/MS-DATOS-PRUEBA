using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.RepositoriesInterfaces;

public interface IContactoRepository
{
    Task<(List<ContactoListResponseDto> contactos, int totalRecords)> GetContactosListAsync(ContactoFilter filter);
    Task<(List<ContactoByIdListResponseDto> contactos, int totalRecords)> GetContactosByIdAsync(ContactoByIdFilter filter);
    Task<OperationResult> CreateContactoAsync(ContactoCreateRequestDto request);
    Task<OperationResult> UpdateContactoAsync(ContactoUpdateRequestDto request);
    Task<OperationResult> DeleteContactoAsync(ContactoDeleteRequestDto request);
    Task<OperationResult> UpdateContactoAutorizadoAsync(ContactoAutorizadoRequestDto request);
}