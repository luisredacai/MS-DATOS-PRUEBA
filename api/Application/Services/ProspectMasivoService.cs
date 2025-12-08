using Amazon.Runtime.Internal;
using api.Application.DTO.Client;
using api.Application.DTO.MasivoProspectTemp;
using AutoMapper;
using Azure.Core;
using domain.Entities;
using domain.RepositoriesInterfaces;
using infrastructure.Repositories;
using lib.on.middleware.Models;

namespace api.Application.Services
{
    public class ProspectMasivoService : IProspectMasivoService
    {
        private readonly IMasivoProspectoRepository masivoProspectoRepository;
        private readonly IMapper mapper;

        public ProspectMasivoService(IMasivoProspectoRepository masivoProspectoRepository, IMapper mapper)
        {
            this.masivoProspectoRepository = masivoProspectoRepository;
            this.mapper = mapper;
        }

        public async Task<OperationResult> CreateMasivoProspectoAsync(ProspectoMasivoCreateRequestDTO request)
        {
            MasivoProspectoCreate prospect = mapper.Map<MasivoProspectoCreate>(request);
            OperationResult result = await masivoProspectoRepository.CreateMasivoProspectoAsync(prospect);
            return result;
        }

        public async Task<OperationResult> DeleteMasivoProspectAsync(int idProspectMasivo)
        {
            MasivoProspectoDelete prospect = new MasivoProspectoDelete
            {
                IdMasivoProspect = idProspectMasivo
            };
            OperationResult result = await masivoProspectoRepository.DeleteMasivoProspectAsync(prospect);
            return result;
        }

        public async Task<MasivoProspectoDetail?> GetMasivoProspectById(int idProspectMasivo)
        {
            MasivoProspectoById prospectFilter = new MasivoProspectoById
            {
                IdMasivoProspecto = idProspectMasivo
            };
            return await masivoProspectoRepository.GetMasivoProspectById(prospectFilter);
        }

        public async Task<PaginatedResponse<MasivoProspectoList>> GetMasivoProspectoListAsync(ProspectMasivoListRequestDTO request)
        {
            MasivoProspectoListRequest domainFilter = new MasivoProspectoListRequest
            {
                IdLote = request.IdLote,
                Page = request.Page,
                PageSize = request.PageSize,

            };
            (IEnumerable<MasivoProspectoList> clients, int totalRecords) = await masivoProspectoRepository.GetMasivoProspectoListAsync(domainFilter);
            List<MasivoProspectoList> clientList = clients?.ToList() ?? new List<MasivoProspectoList>();
            return new PaginatedResponse<MasivoProspectoList>
            {
                List = clientList,
                Pagination = new Pagination(totalRecords, request.Page, request.PageSize)
            };
        }

        public async Task<OperationResult> MigrateToClienteAsync(ProspectMasivoMigrarRequestDTO request)
        {
            MasivoProspectoMigrar prospect = mapper.Map<MasivoProspectoMigrar>(request);
            OperationResult result = await masivoProspectoRepository.MigrateToClienteAsync(prospect);
            return result;
        }

        public async Task<OperationResult> UpdateMasivoProspectAsync(ProspectMasivoUpdateRequestDTO request)
        {
            MasivoProspectoUpdate prospect = mapper.Map<MasivoProspectoUpdate>(request);
            OperationResult result = await masivoProspectoRepository.UpdateMasivoProspectAsync(prospect);
            return result;
        }

        public async Task<OperationResult> UpdateMasivoProspectEstadoAsync(ProspectMasivoUpdateEstadoRequestDTO request)
        {
            MasivoProspectoUpdateEstado prospect = mapper.Map<MasivoProspectoUpdateEstado>(request);
            OperationResult result = await masivoProspectoRepository.UpdateMasivoProspectEstadoAsync(prospect);
            return result;
        }

        public async Task<OperationResult> UpdateMasivoProspectEstadoScoreAsync(ProspectMasivoUpdateScoreRequestDTO request)
        {
            MasivoProspectoUpdateScore prospect = mapper.Map<MasivoProspectoUpdateScore>(request);
            OperationResult result = await masivoProspectoRepository.UpdateMasivoProspectEstadoScoreAsync(prospect);
            return result;
        }
    }
}
