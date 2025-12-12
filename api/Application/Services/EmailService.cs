using lib.on.middleware.Models;
using AutoMapper;
using api.Application.DTO.Email;
using domain.Entities;
using domain.RepositoriesInterfaces;

namespace api.Application.Services;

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
        EmailByContactFilter domainFilter = new EmailByContactFilter
        {
            IdContacto = filter.IdContacto,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
        (IEnumerable<EmailList> emails, int totalRecords) = await emailRepository.GetEmailsByContactIdAsync(domainFilter);
        List<EmailList> emailList = emails?.ToList() ?? new List<EmailList>();
        return new PaginatedResponse<EmailList>
        {
            List = emailList,
            Pagination = new Pagination(totalRecords, filter.Page, filter.PageSize)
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