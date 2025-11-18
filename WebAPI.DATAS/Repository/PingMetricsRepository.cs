using MongoDB.Driver;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using PlasticHouseWebAPI.WebAPI.MODEL.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.DATAS.Repository
{
    public class PingMetricsRepository : IPingMetricsRepository
    {
        private readonly IMongoCollection<PingMetric> _collection;

        public PingMetricsRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<PingMetric>("PingMetrics");
        }

        public async Task AddAsync(PingMetric metric)
        {
            await _collection.InsertOneAsync(metric);
        }

        public async Task<IEnumerable<PingMetric>> GetRecentAsync(int limit = 50)
        {
            var list = await _collection.Find(_ => true)
                                        .SortByDescending(m => m.Timestamp)
                                        .Limit(limit)
                                        .ToListAsync();
            return list;
        }
    }
}
