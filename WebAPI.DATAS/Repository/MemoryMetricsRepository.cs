using MongoDB.Driver;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using PlasticHouseWebAPI.WebAPI.MODEL.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.DATAS.Repository
{
    public class MemoryMetricsRepository : IMemoryMetricsRepository
    {
        private readonly IMongoCollection<MemoryMetric> _collection;

        public MemoryMetricsRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<MemoryMetric>("MemoryMetrics");
        }

        public async Task AddAsync(MemoryMetric metric)
        {
            await _collection.InsertOneAsync(metric);
        }

        public async Task<IEnumerable<MemoryMetric>> GetRecentMetricsAsync(int limit = 100)
        {
            var list = await _collection.Find(_ => true)
                                        .SortByDescending(x => x.Timestamp)
                                        .Limit(limit)
                                        .ToListAsync();
            return list;
        }
    }
}
