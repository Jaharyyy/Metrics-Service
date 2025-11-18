using Microsoft.AspNetCore.Http;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using PlasticHouseWebAPI.WebAPI.MODEL.Repositories;
using System.Diagnostics;
using System.Threading.Tasks;

namespace PlasticHouseWebAPI.Application.Middleware
{
    public class TiempoRespuestaMiddleware
    {
        private readonly RequestDelegate _next;

        public TiempoRespuestaMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context,
                                      ITiempoRespuestaRepository repo)
        {
            var reloj = Stopwatch.StartNew();

            await _next(context);

            reloj.Stop();

            var metric = new TiempoRespuestaMetric
            {
                Metodo = context.Request.Method,
                Ruta = context.Request.Path,
                Milisegundos = reloj.Elapsed.TotalMilliseconds
            };

            await repo.RegistrarAsync(metric);
        }
    }
}

