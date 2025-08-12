using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Domain.RepositoriesInterfaces;

public interface ICorreoRepository
{
    Task<(List<CorreoListResponseDto> correos, int totalRecords)> GetCorreosByContactoAsync(CorreoByContactoFilter filter);
    Task<OperationResult> CreateCorreoAsync(CorreoCreateRequestDto request);
    Task<OperationResult> DeleteCorreoAsync(CorreoDeleteRequestDto request);
}