using infrastructure.Exceptions;
using static infrastructure.Utils.StoredProcedureNames;
using domain.Entities;
using domain.RepositoriesInterfaces;
using domain.Common;
using infrastructure.Persistence;
using infrastructure.Utils;

namespace infrastructure.Repositories
{
    public sealed class MasivoProspectoRepository : IMasivoProspectoRepository
    {
        private readonly IDapperWrapper dapperWrapper;

        public MasivoProspectoRepository(IDapperWrapper dapperWrapper)
        {
            this.dapperWrapper = dapperWrapper ?? throw new ArgumentNullException(nameof(dapperWrapper));
        }

        public async Task<OperationResult> CreateMasivoProspectoAsync(MasivoProspectoCreate request)
        {
            ArgumentNullException.ThrowIfNull(request);

            string parametros = StoredProcedureUtil.FormatParameters(
                request.IdArchivoProspecto?.ToString() ?? string.Empty,
                request.TipoDocumento?.ToString() ?? string.Empty,
                request.NumeroDocumento?.ToString() ?? string.Empty,
                request.RazonSocial?.ToString() ?? string.Empty,
                request.Categoria?.ToString() ?? string.Empty,
                request.Sector?.ToString() ?? string.Empty,
                request.EstadoContribuyente?.ToString() ?? string.Empty,
                request.Territorio?.ToString() ?? string.Empty,
                request.GrupoEconomico?.ToString() ?? string.Empty,
                request.TipoCliente?.ToString() ?? string.Empty,
                request.Score?.ToString() ?? string.Empty,
                request.EstadoScore?.ToString() ?? string.Empty,
                request.Estado,
                request.IdUsuarioCreacion
            );

            object parameters = new { parametros, indice = Indexes.Index10 };

            try
            {
                IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ProspectosMasivos.SpTempMasivoProspecto, parameters);
                return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
            }
            catch (Exception ex)
            {
                throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
            }
        }

        public async Task<OperationResult> UpdateMasivoProspectAsync(MasivoProspectoUpdate request)
        {
            ArgumentNullException.ThrowIfNull(request);

            string parametros = StoredProcedureUtil.FormatParameters(
                request.IdMasivoProspecto,
                request.IdArchivoProspecto?.ToString() ?? string.Empty,
                request.TipoDocumento?.ToString() ?? string.Empty,
                request.NumeroDocumento?.ToString() ?? string.Empty,
                request.RazonSocial?.ToString() ?? string.Empty,
                request.Categoria?.ToString() ?? string.Empty,
                request.Sector?.ToString() ?? string.Empty,
                request.EstadoContribuyente?.ToString() ?? string.Empty,
                request.Territorio?.ToString() ?? string.Empty,
                request.GrupoEconomico?.ToString() ?? string.Empty,
                request.TipoCliente?.ToString() ?? string.Empty,
                request.Score?.ToString() ?? string.Empty,
                request.EstadoScore?.ToString() ?? string.Empty,
                request.Estado,
                request.IdUsuarioModificacion
            );

            object parameters = new { parametros, indice = Indexes.Index20 };

            try
            {
                IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ProspectosMasivos.SpTempMasivoProspecto, parameters);
                return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
            }
            catch (Exception ex)
            {
                throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
            }
        }

        public async Task<OperationResult> UpdateMasivoProspectEstadoAsync(MasivoProspectoUpdateEstado request)
        {
            ArgumentNullException.ThrowIfNull(request);

            string parametros = StoredProcedureUtil.FormatParameters(
                request.IdMasivoProspecto,
                request.Estado,
                request.IdUsuarioModificacion
            );

            object parameters = new { parametros, indice = Indexes.Index30 };

            try
            {
                IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ProspectosMasivos.SpTempMasivoProspecto, parameters);
                return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
            }
            catch (Exception ex)
            {
                throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
            }
        }

        public async Task<OperationResult> UpdateMasivoProspectEstadoScoreAsync(MasivoProspectoUpdateScore request)
        {
            ArgumentNullException.ThrowIfNull(request);

            string parametros = StoredProcedureUtil.FormatParameters(
                request.IdMasivoProspecto,
                request.Score?.ToString() ?? string.Empty,
                request.TipoCliente?.ToString() ?? string.Empty,
                request.EstadoScore?.ToString() ?? string.Empty,
                request.IdUsuarioModificacion
            );

            object parameters = new { parametros, indice = Indexes.Index40 };

            try
            {
                IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ProspectosMasivos.SpTempMasivoProspecto, parameters);
                return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
            }
            catch (Exception ex)
            {
                throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivo, ex);
            }
        }

        public async Task<OperationResult> MigrateToClienteAsync(MasivoProspectoMigrar request)
        {
            ArgumentNullException.ThrowIfNull(request);

            string parametros = StoredProcedureUtil.FormatParameters(request.IdLote);
            object parameters = new { parametros, indice = Indexes.IndexNull };

            try
            {
                IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ProspectosMasivos.SpMigrarProspectoCliente, parameters);
                return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
            }
            catch (Exception ex)
            {
                throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivoMigrar, ex);
            }
        }

        public async Task<(IEnumerable<MasivoProspectoList> prospects, int totalRecords)> GetMasivoProspectoListAsync(MasivoProspectoListRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            string parametros = StoredProcedureUtil.FormatParameters(
                request.IdLote,
                request.Page,
                request.PageSize
            );

            object parameters = new { parametros, indice = Indexes.IndexNull };

            try
            {
                (IEnumerable<MasivoProspectoList> prospects, IEnumerable<TotalRecordsResult> countResult) =
                    await dapperWrapper.QueryMultipleAsync<MasivoProspectoList, TotalRecordsResult>(ProspectosMasivos.SpListarMasivoProspecto, parameters);

                return (prospects ?? Enumerable.Empty<MasivoProspectoList>(), countResult?.FirstOrDefault()?.TotalRecords ?? 0);
            }
            catch (Exception ex)
            {
                throw new RepositoryException(OperationMessages.RepositoryErrors.GetClients, ex);
            }
        }

        public async Task<MasivoProspectoDetail?> GetMasivoProspectById(MasivoProspectoById filter)
        {
            string parametros = StoredProcedureUtil.FormatParameters(
                filter.IdMasivoProspecto
            );
            object parameters = new { parametros, indice = Indexes.IndexNull };

            try
            {
                IEnumerable<MasivoProspectoDetail> result = await dapperWrapper.QueryAsync<MasivoProspectoDetail>(ProspectosMasivos.SpConsultarMasivoProspecto, parameters);
                return result?.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivoConsultar, ex);

            }
        }

        public async Task<OperationResult> DeleteMasivoProspectAsync(MasivoProspectoDelete request)
        {
            ArgumentNullException.ThrowIfNull(request);

            string parametros = StoredProcedureUtil.FormatParameters(
                request.IdMasivoProspect
            );

            object parameters = new { parametros, indice = Indexes.Index50 };

            try
            {
                IEnumerable<OperationResult> result = await dapperWrapper.QueryAsync<OperationResult>(ProspectosMasivos.SpTempMasivoProspecto, parameters);
                return result?.FirstOrDefault() ?? OperationMessages.DefaultError;
            }
            catch (Exception ex)
            {
                throw new RepositoryException(OperationMessages.RepositoryErrors.ProspectoTempMasivoDelete, ex);
            }
        }
    }
}
