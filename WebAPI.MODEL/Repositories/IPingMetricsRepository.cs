using System.Collections.Generic;
using System.Threading.Tasks;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;

namespace PlasticHouseWebAPI.WebAPI.MODEL.Repositories
{
    public interface IPingMetricsRepository
    {
        Task AddAsync(PingMetric metric);
        Task<IEnumerable<PingMetric>> GetRecentAsync(int limit = 50);
    }
}

