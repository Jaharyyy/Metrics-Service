

namespace WebAPI.DATAS.Configuration
{
    // Usamos el nombre MongoDbSettings (sin la S mayúscula en el medio)
    public class MongoDBSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string DatabaseName { get; set; } = string.Empty;

        // ELIMINAR: CollectionIntervalSeconds y EndpointsToMonitor
    }
}