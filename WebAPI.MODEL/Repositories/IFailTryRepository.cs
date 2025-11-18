using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PlasticHouseWebAPI.WebAPI.MODEL.Repositories
{
    public interface IIntentosFallidosRepository
    {
        Task RegistrarAsync(IntentoFallidoMetric metric);
        Task<IEnumerable<IntentoFallidoMetric>> ObtenerRecientesAsync(int limite = 50);
    }
}

