using Domain.Entities;
using Application.DTO.Contacto;
using lib.on.middleware.Models;

namespace Application.Services;

public interface IContactoService
{
    Task<PaginatedResponse<ContactoListResponseDto>> GetContactosListAsync(ContactoFilterRequestDto filter);
    Task<PaginatedResponse<ContactoByIdListResponseDto>> GetContactosByIdAsync(ContactoByIdFilterRequestDto filter);
    Task<OperationResult> CreateContactoAsync(ContactoCreateRequestDto request);
    Task<OperationResult> UpdateContactoAsync(ContactoUpdateRequestDto request);
    Task<OperationResult> DeleteContactoAsync(ContactoDeleteRequestDto request);
    Task<OperationResult> UpdateContactoAutorizadoAsync(ContactoAutorizadoRequestDto request);
}