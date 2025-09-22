using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DATAS.Repository;
using WebAPI.MODEL.DTO;
using WebAPI.MODEL;
using Microsoft.AspNetCore.Authorization;

namespace PlasticHouseWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly SalesRepository _repository;

        public SalesController(SalesRepository repository)
        {
            _repository = repository;
        }

        [Authorize(Roles = "Administrador,Empleado")] 
        [HttpGet("Obtener_Ventas")]
        public IEnumerable<SALE> Obtener_Ventas()
        {
            var registers = _repository.Obtener_Ventas();
            return registers;
        }

        [Authorize(Roles = "Administrador,Empleado")]
        [HttpPost("insertar_venta")]
        public ActionResult<SaleResponseDTO> insertar_venta([FromBody] CreateSaleDTO saleDto)
        {
            try
            {
                // Validaciones
                if (saleDto == null)
                {
                    return BadRequest(new { message = "Los datos de la venta son requeridos" });
                }

                if (saleDto.Id_Cliente <= 0)
                {
                    return BadRequest(new { message = "El ID del cliente es requerido" });
                }

                if (saleDto.Detalle_Venta == null || !saleDto.Detalle_Venta.Any())
                {
                    return BadRequest(new { message = "Debe incluir al menos un producto en la venta" });
                }

                // Validar cada producto
                foreach (var detail in saleDto.Detalle_Venta)
                {
                    if (detail.Id_Productos <= 0)
                    {
                        return BadRequest(new { message = "Todos los productos deben tener un ID válido" });
                    }
                    if (detail.Cantidad <= 0)
                    {
                        return BadRequest(new { message = "Todas las cantidades deben ser mayores a 0" });
                    }
                }

                // Ya no necesitas mapear, usa directamente saleDto.Detalle_Venta
                var result = _repository.insertar_venta(saleDto, saleDto.Detalle_Venta);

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
                return StatusCode(500, new
                {
                    message = "Error interno del servidor",
                    error = ex.Message
                });
            }
        }
    }
}
