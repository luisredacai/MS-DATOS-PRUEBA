using domain.Entities;

namespace domain.RepositoriesInterfaces;

public interface IProspectRepository
{
    Task<(IEnumerable<ProspectList> feasibilities, int totalRecords)> GetMassProspectLoadHeaderAsync(ProspectFilter filter);

}

