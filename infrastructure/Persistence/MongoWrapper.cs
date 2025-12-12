using MongoDB.Driver;
using Microsoft.Extensions.Configuration;

namespace infrastructure.Persistence;

public class MongoWrapper : IMongoWrapper
{
    private readonly IMongoDatabase _database;

    public MongoWrapper(IConfiguration configuration, string connectionStringKey = "MongoSettings:ConnectionString", string databaseKey = "MongoSettings:Database")
    {
<<<<<<< HEAD
        try
        {
            string connectionString = configuration[connectionStringKey]
                                   ?? throw new InvalidOperationException($"Mongo connection string '{connectionStringKey}' not found.");
            string databaseName = configuration[databaseKey]
                               ?? throw new InvalidOperationException($"Mongo database name '{databaseKey}' not found.");

            MongoClient client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }
        catch (InvalidOperationException ex)
        {
            // Log el error de configuración
            Console.WriteLine($"MongoDB Configuration Error: {ex.Message}");
            _database = null; // O asignar una instancia por defecto
        }
        catch (MongoException ex)
        {
            // Log el error de conexión a MongoDB
            Console.WriteLine($"MongoDB Connection Error: {ex.Message}");
            _database = null;
        }
        catch (Exception ex)
        {
            // Log cualquier otro error
            Console.WriteLine($"MongoDB Initialization Error: {ex.Message}");
            _database = null;
        }
=======
        string connectionString = configuration[connectionStringKey]
                               ?? throw new InvalidOperationException($"Mongo connection string '{connectionStringKey}' not found.");

        string databaseName = configuration[databaseKey]
                           ?? throw new InvalidOperationException($"Mongo database name '{databaseKey}' not found.");

        MongoClient client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);
>>>>>>> feature/implementacion_prospecto
    }

    public IMongoCollection<T> GetCollection<T>(string collectionName)
    {
        return _database.GetCollection<T>(collectionName);
    }
}
