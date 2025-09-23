using MongoDB.Driver;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Persistence;

public class MongoWrapper : IMongoWrapper
{
    private readonly IMongoDatabase _database;

    public MongoWrapper(IConfiguration configuration, string connectionStringKey = "MongoSettings:ConnectionString", string databaseKey = "MongoSettings:Database")
    {
        var connectionString = configuration[connectionStringKey]
                               ?? throw new InvalidOperationException($"Mongo connection string '{connectionStringKey}' not found.");

        var databaseName = configuration[databaseKey]
                           ?? throw new InvalidOperationException($"Mongo database name '{databaseKey}' not found.");

        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<T> GetCollection<T>(string collectionName)
    {
        return _database.GetCollection<T>(collectionName);
    }
}
