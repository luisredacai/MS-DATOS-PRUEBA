using Domain.Entities;
using Application.DTO.Email;
using lib.on.middleware.Models;
using Domain.RepositoriesInterfaces;
using AutoMapper;

namespace Application.Services;

public class EmailService : IEmailService
{
    private readonly IEmailRepository emailRepository;
    private readonly IMapper mapper;

    public EmailService(IEmailRepository emailRepository, IMapper mapper)
    {
        this.emailRepository = emailRepository;
        this.mapper = mapper;
    }

    public async Task<PaginatedResponse<EmailList>> GetEmailsByContactIdAsync(EmailByContactFilterRequestDto filter)
    {
        var domainFilter = new EmailByContactFilter
        {
            idContacto = filter.idContacto,
            page = filter.page,
            pageSize = filter.pageSize
        };
        var (emails, totalRecords) = await emailRepository.GetEmailsByContactIdAsync(domainFilter);
        return new PaginatedResponse<EmailList>
        {
            List = emails,
            Pagination = new Pagination(totalRecords, filter.page, filter.pageSize)
        };
    }

    public async Task<OperationResult> CreateEmailAsync(EmailCreate request)
    {
        return await emailRepository.CreateEmailAsync(request);
    }

    public async Task<OperationResult> DeleteEmailAsync(EmailDelete request)
    {
        return await emailRepository.DeleteEmailAsync(request);
    }
}