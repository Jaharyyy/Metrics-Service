using MongoDB.Driver;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using PlasticHouseWebAPI.WebAPI.MODEL.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebAPI.DATAS.Repository
{
    public class TokenUsoRepository : ITokenUsoRepository
    {
        private readonly IMongoCollection<TokenUsoMetric> _coleccion;

        public TokenUsoRepository(IMongoDatabase db)
        {
            _coleccion = db.GetCollection<TokenUsoMetric>("TokenUsoMetrics");
        }

        public async Task RegistrarAsync(TokenUsoMetric metric)
        {
            await _coleccion.InsertOneAsync(metric);
        }

        public async Task<IEnumerable<TokenUsoMetric>> ObtenerRecientesAsync(int limite = 100)
        {
            return await _coleccion.Find(_ => true)
                .SortByDescending(x => x.Fecha)
                .Limit(limite)
                .ToListAsync();
        }
    }
}


