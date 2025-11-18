using Microsoft.AspNetCore.Http;
using PlasticHouseWebAPI.WebAPI.MODEL.Repositories;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Threading.Tasks;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PlasticHouseWebAPI.Application.Middleware
{
    public class TokenUsoMiddleware
    {
        private readonly RequestDelegate _next;

        public TokenUsoMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context,
                                      ITokenUsoRepository repo)
        {
            string token = context.Request.Headers["Authorization"];

            if (!string.IsNullOrEmpty(token) && token.StartsWith("Bearer "))
            {
                token = token.Replace("Bearer ", "").Trim();

                var handler = new JwtSecurityTokenHandler();
                bool valido = handler.CanReadToken(token);
                string usuario = "desconocido";

                try
                {
                    var jwt = handler.ReadJwtToken(token);
                    usuario = jwt.Claims.FirstOrDefault(c =>
                        c.Type == ClaimTypes.Name || c.Type == "unique_name")?.Value
                        ?? "sin-usuario";
                }
                catch { valido = false; }

                // Hash del token para NO guardar el token completo
                string tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

                var metric = new TokenUsoMetric
                {
                    TokenHash = tokenHash,
                    Usuario = usuario,
                    Ruta = context.Request.Path,
                    Ip = context.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
                    Valido = valido,
                    Fecha = DateTime.UtcNow
                };

                await repo.RegistrarAsync(metric);
            }

            await _next(context);
        }
    }
}

