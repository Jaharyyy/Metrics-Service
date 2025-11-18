using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PlasticHouseWebAPI.WebAPI.MODEL.Repositories
{
    public interface ITiempoRespuestaRepository
    {
        Task RegistrarAsync(TiempoRespuestaMetric metric);
        Task<IEnumerable<TiempoRespuestaMetric>> ObtenerRecientesAsync(int limite = 50);
    }
}
