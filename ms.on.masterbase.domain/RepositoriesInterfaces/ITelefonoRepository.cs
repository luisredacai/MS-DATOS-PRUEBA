using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.RepositoriesInterfaces;

public interface ITelefonoRepository
{
    Task<(List<TelefonoListResponseDto> telefonos, int totalRecords)> GetTelefonosByContactoAsync(TelefonoByContactoFilter filter);
    Task<OperationResult> CreateTelefonoAsync(TelefonoCreateRequestDto request);
    Task<OperationResult> DeleteTelefonoAsync(TelefonoDeleteRequestDto request);
}