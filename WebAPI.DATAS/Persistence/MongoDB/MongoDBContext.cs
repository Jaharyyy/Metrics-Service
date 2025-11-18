using MongoDB.Driver;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;


namespace PlasticHouseWebAPI.WebAPI.DATAS.Persistence.MongoDB;


public class MongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
}


public class MongoDBContext
{
    private readonly IMongoDatabase _database;
    public MongoDBContext(MongoDbSettings settings)
    {
        var client = new MongoClient(settings.ConnectionString);
        _database = client.GetDatabase(settings.DatabaseName);
    }


    public IMongoCollection<MemoryMetric> MemoryMetrics => _database.GetCollection<MemoryMetric>("memory_metrics");
}