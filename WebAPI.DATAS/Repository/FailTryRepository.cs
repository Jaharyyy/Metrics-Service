using MongoDB.Driver;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using PlasticHouseWebAPI.WebAPI.MODEL.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebAPI.DATAS.Repository
{
    public class IntentosFallidosRepository : IIntentosFallidosRepository
    {
        private readonly IMongoCollection<IntentoFallidoMetric> _coleccion;

        public IntentosFallidosRepository(IMongoDatabase db)
        {
            _coleccion = db.GetCollection<IntentoFallidoMetric>("IntentosFallidosMetrics");
        }

        public async Task RegistrarAsync(IntentoFallidoMetric metric)
        {
            await _coleccion.InsertOneAsync(metric);
        }

        public async Task<IEnumerable<IntentoFallidoMetric>> ObtenerRecientesAsync(int limite = 50)
        {
            return await _coleccion.Find(_ => true)
                .SortByDescending(x => x.Fecha)
                .Limit(limite)
                .ToListAsync();
        }
    }
}

