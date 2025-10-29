using MongoDB.Driver;

namespace infrastructure.Persistence;

public interface IMongoWrapper
{
    IMongoCollection<T> GetCollection<T>(string collectionName);
}
