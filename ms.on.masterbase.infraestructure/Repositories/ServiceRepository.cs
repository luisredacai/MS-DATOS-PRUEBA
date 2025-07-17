using Domain.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

public class ServiceRepository : IServiceRepository
{
    private readonly IDapperWrapper dapperWrapper;

    public ServiceRepository(IDapperWrapper dapperWrapper)
    {
        this.dapperWrapper = dapperWrapper;
    }

    public async Task<(List<Server> servers, int totalRecords)> GetServersListAsync(ServerFilter filter)
    {
        try
        {
            object parameters = new
            {
                Environment = filter.Environment,
                ServerType = filter.ServerType,
                Status = filter.Status,
                Page = filter.Page,
                PageSize = filter.PageSize
            };

            (IEnumerable<Server> servers, IEnumerable<int> countResult) = 
                await dapperWrapper.QueryMultipleAsync<Server, int>("sp_GetServersList", parameters);

            List<Server> serversList = servers.ToList();
            int totalRecords = countResult.FirstOrDefault();

            return (serversList, totalRecords);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<Server?> GetServerByIdAsync(int id)
    {
        try
        {
            object parameters = new { Id = id };
            
            Server? server = await dapperWrapper.QueryFirstOrDefaultAsync<Server>("sp_GetServerById", parameters);
            
            return server;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<Server> CreateServerAsync(Server server)
    {
        try
        {
            object parameters = new
            {
                Name = server.Name,
                IpAddress = server.IpAddress,
                Environment = server.Environment,
                OperatingSystem = server.OperatingSystem,
                ServerType = server.ServerType,
                Status = server.Status,
                Description = server.Description,
                Location = server.Location,
                Owner = server.Owner,
                MaintenanceWindow = server.MaintenanceWindow,
                LastHealthCheck = server.LastHealthCheck,
                Specifications = server.Specifications,
                CreatedBy = server.CreatedBy
            };

            Server? createdServer = await dapperWrapper.QueryFirstOrDefaultAsync<Server>("sp_CreateServer", parameters);

            if (createdServer == null)
            {
                throw new InvalidOperationException("Failed to create server");
            }

            return createdServer;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<Server> UpdateServerAsync(Server server)
    {
        try
        {
            object parameters = new
            {
                Id = server.Id,
                Name = server.Name,
                IpAddress = server.IpAddress,
                Environment = server.Environment,
                OperatingSystem = server.OperatingSystem,
                ServerType = server.ServerType,
                Status = server.Status,
                Description = server.Description,
                Location = server.Location,
                Owner = server.Owner,
                MaintenanceWindow = server.MaintenanceWindow,
                LastHealthCheck = server.LastHealthCheck,
                Specifications = server.Specifications,
                UpdatedBy = server.UpdatedBy
            };

            Server? updatedServer = await dapperWrapper.QueryFirstOrDefaultAsync<Server>("sp_UpdateServer", parameters);

            if (updatedServer == null)
            {
                throw new InvalidOperationException("Failed to update server");
            }

            return updatedServer;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<bool> DeleteServerAsync(int id, string deletedBy)
    {
        try
        {
            object parameters = new
            {
                Id = id,
                DeletedBy = deletedBy
            };

            int affectedRows = await dapperWrapper.ExecuteAsync("sp_DeleteServer", parameters);
            bool success = affectedRows > 0;

            return success;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<bool> ExistsServerByNameAsync(string name, int? excludeId = null)
    {
        try
        {
            object parameters = new
            {
                Name = name,
                ExcludeId = excludeId
            };

            string storedProcedure = excludeId.HasValue ? "sp_ExistsServerByNameExcluding" : "sp_ExistsServerByName";
            
            int count = await dapperWrapper.ExecuteScalarAsync<int>(storedProcedure, parameters);
            bool exists = count > 0;
            
            return exists;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<bool> ExistsServerByIpAsync(string ipAddress, int? excludeId = null)
    {
        try
        {
            object parameters = new
            {
                IpAddress = ipAddress,
                ExcludeId = excludeId
            };

            string storedProcedure = excludeId.HasValue ? "sp_ExistsServerByIpExcluding" : "sp_ExistsServerByIp";
            
            int count = await dapperWrapper.ExecuteScalarAsync<int>(storedProcedure, parameters);
            bool exists = count > 0;
            
            return exists;
        }
        catch (Exception ex)
        {
            throw;
        }
    }
} 