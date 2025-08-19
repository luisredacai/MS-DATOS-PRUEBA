using Domain.Entities;
using Application.DTO.Phone;
using lib.on.middleware.Models;

namespace Application.Services;

public interface IPhoneService
{
    Task<PaginatedResponse<PhoneList>> GetPhonesByContactIdAsync(PhoneByContactFilterRequestDto filter);
    Task<OperationResult> CreatePhoneAsync(PhoneCreate request);
    Task<OperationResult> DeletePhoneAsync(PhoneDelete request);
}