using MongoDB.Driver;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using PlasticHouseWebAPI.WebAPI.MODEL.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebAPI.DATAS.Repository
{
    public class TiempoRespuestaRepository : ITiempoRespuestaRepository
    {
        private readonly IMongoCollection<TiempoRespuestaMetric> _coleccion;

        public TiempoRespuestaRepository(IMongoDatabase db)
        {
            _coleccion = db.GetCollection<TiempoRespuestaMetric>("TiempoRespuestaMetrics");
        }

        public async Task RegistrarAsync(TiempoRespuestaMetric metric)
        {
            await _coleccion.InsertOneAsync(metric);
        }

        public async Task<IEnumerable<TiempoRespuestaMetric>> ObtenerRecientesAsync(int limite = 50)
        {
            return await _coleccion.Find(_ => true)
                .SortByDescending(x => x.Fecha)
                .Limit(limite)
                .ToListAsync();
        }
    }
}

