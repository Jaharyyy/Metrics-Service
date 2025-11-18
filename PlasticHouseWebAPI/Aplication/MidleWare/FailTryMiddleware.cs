using Microsoft.AspNetCore.Http;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using PlasticHouseWebAPI.WebAPI.MODEL.Repositories;
using System.Threading.Tasks;

namespace PlasticHouseWebAPI.Application.Middleware
{
    public class IntentosFallidosMiddleware
    {
        private readonly RequestDelegate _next;

        public IntentosFallidosMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context,
                                      IIntentosFallidosRepository repo)
        {
            await _next(context);

            if (context.Response.StatusCode >= 400)
            {
                var intento = new IntentoFallidoMetric
                {
                    Metodo = context.Request.Method,
                    Ruta = context.Request.Path,
                    Codigo = context.Response.StatusCode,
                    Ip = context.Connection.RemoteIpAddress?.ToString() ?? "desconocida"
                };

                await repo.RegistrarAsync(intento);
            }
        }
    }
}
