using api.Application.DTO.MasivoProspectTemp;
using domain.Entities;
using lib.on.middleware.Models;

namespace api.Application.Services;
public interface IProspectMasivoService
{
    Task<OperationResult> CreateMasivoProspectoAsync(ProspectoMasivoCreateRequestDTO request);

    Task<OperationResult> UpdateMasivoProspectAsync(ProspectMasivoUpdateRequestDTO request);

    Task<OperationResult> UpdateMasivoProspectEstadoAsync(ProspectMasivoUpdateEstadoRequestDTO request);

    Task<OperationResult> UpdateMasivoProspectEstadoScoreAsync(ProspectMasivoUpdateScoreRequestDTO request);
    
    Task<OperationResult> DeleteMasivoProspectAsync(ProspectMasivoDeleteRequestDTO request);
    
    Task<OperationResult> MigrateToClienteAsync(ProspectMasivoMigrarRequestDTO request);

    Task<PaginatedResponse<MasivoProspectoList>> GetMasivoProspectoListAsync(ProspectMasivoListRequestDTO request);

    Task<MasivoProspectoDetail?> GetMasivoProspectById(ProspectMasivoByIdRequestDTO request);

}
