using lib.on.middleware.Models;
using api.Application.DTO.Phone;
using domain.Entities;

namespace api.Application.Services;

public interface IPhoneService
{
    Task<PaginatedResponse<PhoneList>> GetPhonesByContactIdAsync(PhoneByContactFilterRequestDto filter);
    Task<OperationResult> CreatePhoneAsync(PhoneCreate request);
    Task<OperationResult> DeletePhoneAsync(PhoneDelete request);
}