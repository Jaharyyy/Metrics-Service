using MongoDB.Driver;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using PlasticHouseWebAPI.WebAPI.MODEL.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebAPI.DATAS.Repository
{
    public class RequestMetricsRepository : IRequestMetricsRepository
    {
        private readonly IMongoCollection<RequestMetric> _collection;

        public RequestMetricsRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<RequestMetric>("RequestMetrics");
        }

        public async Task AddAsync(RequestMetric metric)
        {
            await _collection.InsertOneAsync(metric);
        }

        public async Task<IEnumerable<RequestMetric>> GetRecentAsync(int limit = 50)
        {
            return await _collection.Find(_ => true)
                .SortByDescending(x => x.Timestamp)
                .Limit(limit)
                .ToListAsync();
        }
    }
}

