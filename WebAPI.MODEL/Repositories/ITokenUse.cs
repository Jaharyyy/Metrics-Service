using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PlasticHouseWebAPI.WebAPI.MODEL.Repositories
{
    public interface ITokenUsoRepository
    {
        Task RegistrarAsync(TokenUsoMetric metric);
        Task<IEnumerable<TokenUsoMetric>> ObtenerRecientesAsync(int limite = 100);
    }
}
