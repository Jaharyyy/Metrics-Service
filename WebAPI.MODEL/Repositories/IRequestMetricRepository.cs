using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PlasticHouseWebAPI.WebAPI.MODEL.Repositories
{
    public interface IRequestMetricsRepository
    {
        Task AddAsync(RequestMetric metric);
        Task<IEnumerable<RequestMetric>> GetRecentAsync(int limit = 50);
    }
}

