using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DATAS.Repository;
using WebAPI.MODEL.DTO;
using WebAPI.MODEL;
using Microsoft.AspNetCore.Authorization;
using System.Linq; // Necesario para .ToList() y .Any()
using Microsoft.Extensions.Logging;
using System;

namespace PlasticHouseWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        // Campos de Repositorio y Logger (Unificados y consistentes)
        private readonly SalesRepository _salesRepository;
        private readonly ILogger<SalesController> _logger;

        // Constructor ÚNICO
        public SalesController(SalesRepository repository, ILogger<SalesController> logger)
        {
            _logger = logger;
            _salesRepository = repository;
        }

        [Authorize(Roles = "Administrador,Empleado")]
        [HttpGet("Obtener_Ventas")]
        public IEnumerable<SALE> Obtener_Ventas()
        {
            var registers = _salesRepository.Obtener_Ventas();
            return registers;
        }

        [Authorize(Roles = "Administrador, Empleado")]
        [HttpGet("cliente/{id}")]
        public ActionResult<IEnumerable<SALE>> Obtener_VentasPorCliente([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest("Id_Cliente inválido.");

            var ventas = _salesRepository.Obtener_VentasPorCliente(id);
            if (ventas == null || !ventas.Any())
                return NotFound("No se encontraron ventas para ese cliente.");

            return Ok(ventas);
        }

        // MÉTODO MÓVIL (Síncrono) - MANTENIDO Y CORREGIDO
        [Authorize(Roles = "Administrador,Empleado")]
        [HttpPost("insertar_venta")]
        public ActionResult<SaleResponseDTO> insertar_venta([FromBody] CreateSaleDTO saleDto)
        {
            try
            {
                // Validaciones
                if (saleDto == null || saleDto.Id_Cliente <= 0 || saleDto.Detalle_Venta == null || !saleDto.Detalle_Venta.Any())
                {
                    return BadRequest(new { message = "Datos de venta incompletos o inválidos." });
                }

                foreach (var detail in saleDto.Detalle_Venta)
                {
                    if (detail.Id_Productos <= 0 || detail.Cantidad <= 0)
                    {
                        return BadRequest(new { message = "Todos los productos deben tener ID y cantidad válidos." });
                    }
                }

                // Llama al método SÍNCRONO del repositorio
                var result = _salesRepository.insertar_venta(saleDto, saleDto.Detalle_Venta.ToList());

                // CORRECCIÓN CS0029: Usar .Result para obtener el valor booleano
                if (result.Result)
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al insertar venta desde la aplicación móvil.");
                return StatusCode(500, new
                {
                    message = "Error interno del servidor",
                    error = ex.Message
                });
            }
        }

        // MÉTODO NUEVO (Asíncrono) - CORREGIDO
        [Authorize(Roles = "Administrador,Empleado")]
        [HttpPost("CreateSale")]
        public async Task<IActionResult> CreateSale([FromBody] CreateSaleDTO saleDto)
        {
            try
            {
                // Llama al método ASÍNCRONO del repositorio
                var newSale = await _salesRepository.InsertarVentaAsync(saleDto, saleDto.Detalle_Venta.ToList());

                if (newSale.Result)
                {
                    // MÉTRICA DE NEGOCIO
                    _logger.LogInformation(
                        "BUSINESS METRIC: Transaction Completed. Type: Sale, Message: {Message}",
                        newSale.Message.FirstOrDefault());

                    return Ok(newSale);
                }
                else
                {
                    return StatusCode((int)newSale.StatusCode, newSale);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar la venta asíncrona.");
                return StatusCode(500, new
                {
                    message = "Error interno del servidor",
                    error = ex.Message
                });
            }
        }
    }
}