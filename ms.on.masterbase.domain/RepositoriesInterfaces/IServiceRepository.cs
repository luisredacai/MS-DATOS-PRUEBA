using Domain.Entities;

namespace Domain.Interfaces;

public interface IServiceRepository
{
    Task<(List<Server> servers, int totalRecords)> GetServersListAsync(ServerFilter filter);
    Task<Server?> GetServerByIdAsync(int id);
    Task<Server> CreateServerAsync(Server server);
    Task<Server> UpdateServerAsync(Server server);
    Task<bool> DeleteServerAsync(int id, string deletedBy);
    
    Task<bool> ExistsServerByNameAsync(string name, int? excludeId = null);
    Task<bool> ExistsServerByIpAsync(string ipAddress, int? excludeId = null);
}

public class ServerFilter
{
    public string? Environment { get; set; }
    public string? ServerType { get; set; }
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
} 