using domain.Entities;

namespace domain.RepositoriesInterfaces;

public interface IMasivoProspectoRepository
{
    Task<OperationResult> CreateMasivoProspectoAsync(MasivoProspectoCreate request);

    Task<OperationResult> UpdateMasivoProspectAsync(MasivoProspectoUpdate request);

    Task<OperationResult> UpdateMasivoProspectEstadoAsync(MasivoProspectoUpdateEstado request);

    Task<OperationResult> UpdateMasivoProspectEstadoScoreAsync(MasivoProspectoUpdateScore request);

    Task<OperationResult> DeleteMasivoProspectAsync(MasivoProspectoDelete request);

    Task<OperationResult> MigrateToClienteAsync(MasivoProspectoMigrar request);

    Task<(IEnumerable<MasivoProspectoList> prospects, int totalRecords)> GetMasivoProspectoListAsync(MasivoProspectoListRequest request);

    Task<MasivoProspectoDetail?> GetMasivoProspectById(MasivoProspectoById filter);
}

