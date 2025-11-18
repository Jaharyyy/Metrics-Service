using Microsoft.AspNetCore.Http;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using PlasticHouseWebAPI.WebAPI.MODEL.Repositories;
using System.Threading.Tasks;

namespace PlasticHouseWebAPI.Application.Middleware
{
    public class RequestMetricsMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestMetricsMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context,
            IRequestMetricsRepository repository)
        {
            var metric = new RequestMetric
            {
                Method = context.Request.Method,
                Path = context.Request.Path
            };

            await repository.AddAsync(metric);

            await _next(context);
        }
    }
}
