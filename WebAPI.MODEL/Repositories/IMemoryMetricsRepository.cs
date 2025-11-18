using System.Collections.Generic;
using System.Threading.Tasks;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;

namespace PlasticHouseWebAPI.WebAPI.MODEL.Repositories
{
    public interface IMemoryMetricsRepository
    {
        Task AddAsync(MemoryMetric metric);
        Task<IEnumerable<MemoryMetric>> GetRecentMetricsAsync(int limit = 100);
    }
}
