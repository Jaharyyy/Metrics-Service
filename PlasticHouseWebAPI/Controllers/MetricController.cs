using Microsoft.AspNetCore.Mvc;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using PlasticHouseWebAPI.WebAPI.MODEL.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PlasticHouseWebAPI.WebAPI.Controllers
{
    [ApiController]
    [Route("api/metricas")]
    public class MetricsController : ControllerBase
    {
        private readonly IMemoryMetricsRepository _memoryRepo;
        private readonly IPingMetricsRepository _pingRepo;
        private readonly IRequestMetricsRepository _requestRepo;
        private readonly ITiempoRespuestaRepository _tiempoRepo;
        private readonly IIntentosFallidosRepository _fallidosRepo;
        private readonly ITokenUsoRepository _tokenRepo;






        public MetricsController(
            IMemoryMetricsRepository memoryRepo,
            IPingMetricsRepository pingRepo,
            IRequestMetricsRepository requestRepo,
            ITiempoRespuestaRepository tiempoRepo,
            IIntentosFallidosRepository fallidosRepo,
            ITokenUsoRepository tokenRepo)
        {
            _memoryRepo = memoryRepo;
            _pingRepo = pingRepo;
            _requestRepo = requestRepo;
            _tiempoRepo = tiempoRepo;
            _fallidosRepo = fallidosRepo;
            _tokenRepo = tokenRepo;


        }

        // ============================================================================
        // MÉTRICAS DE MEMORIA
        // ============================================================================

        // GET: api/metricas/memoria/recientes
        [HttpGet("memoria/recientes")]
        public async Task<IActionResult> ObtenerMemoriaReciente([FromQuery] int limite = 100)
        {
            var metricas = await _memoryRepo.GetRecentMetricsAsync(limite);
            return Ok(metricas);
        }

        // GET: api/metricas/memoria/resumen
        [HttpGet("memoria/resumen")]
        public async Task<IActionResult> ObtenerResumenMemoria([FromQuery] int limite = 100)
        {
            var metricas = await _memoryRepo.GetRecentMetricsAsync(limite);
            var lista = metricas.ToList();

            var resumen = new
            {
                Total = lista.Count,
                PromedioMB = lista.Any() ? lista.Average(m => m.ProcessMemoryMB) : 0,
                MaximoMB = lista.Any() ? lista.Max(m => m.ProcessMemoryMB) : 0,
                MinimoMB = lista.Any() ? lista.Min(m => m.ProcessMemoryMB) : 0,
                Warnings = lista.Count(m => m.Status == "Warning"),
                Criticos = lista.Count(m => m.Status == "Critical")
            };

            return Ok(resumen);
        }

        // ============================================================================
        // MÉTRICAS DE PING
        // ============================================================================

        // GET: api/metricas/ping/recientes
        [HttpGet("ping/recientes")]
        public async Task<IActionResult> ObtenerPingReciente([FromQuery] int limite = 50)
        {
            var pings = await _pingRepo.GetRecentAsync(limite);
            return Ok(pings);
        }

        // ============================================================================
        // MÉTRICAS DE SOLICITUDES (REQUEST COUNT)
        // ============================================================================

        // GET: api/metricas/solicitudes/recientes
        [HttpGet("solicitudes/recientes")]
        public async Task<IActionResult> ObtenerSolicitudesRecientes([FromQuery] int limite = 50)
        {
            var solicitudes = await _requestRepo.GetRecentAsync(limite);
            return Ok(solicitudes);
        }

        // ============================================================================
        // MÉTRICA DE TIEMPO DE RESPUESTA
        // ============================================================================

        // GET: api/metricas/tiempo/respuesta
        [HttpGet("tiempo/respuesta")]
        public async Task<IActionResult> ObtenerTiemposRespuesta([FromQuery] int limite = 50)
        {
            var tiempos = await _tiempoRepo.ObtenerRecientesAsync(limite);
            return Ok(tiempos);
        }

        // ============================================================================
        // MÉTRICAS DE INTENTOS FALLIDOS
        // ============================================================================
        [HttpGet("seguridad/intentros-fallidos/recientes")]
        public async Task<IActionResult> ObtenerIntentosFallidos([FromQuery] int limite = 50)
        {
            var intentos = await _fallidosRepo.ObtenerRecientesAsync(limite);
            return Ok(intentos);
        }

        // ============================================================================
        // MÉTRICAS DE USO DE TOKENS
        // ============================================================================
        [HttpGet("tokens/uso/recientes")]
        public async Task<IActionResult> ObtenerUsoTokens([FromQuery] int limite = 100)
        {
            var metricas = await _tokenRepo.ObtenerRecientesAsync(limite);
            return Ok(metricas);
        }


    }
}

