using MongoDB.Driver;

namespace Infrastructure.Persistence;

public interface IMongoWrapper
{
    IMongoCollection<T> GetCollection<T>(string collectionName);
}
