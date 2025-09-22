using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DATAS.Repository;
using WebAPI.MODEL;
using WebAPI.MODEL.DTO;

namespace PlasticHouseWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        InvoiceREPOSITORY _repository = new InvoiceREPOSITORY();
        [Authorize(Roles = "Administrador , Empleado")]
        [HttpGet("MostrarColaImpresion")]
        public List<INVOICE> MostrarColaImpresion()
        {
            _repository.LlenarColaImpresion();
            var ObtenerFacturasNoImpresas = _repository.ObtenerFacturasNoImpresas();
            return ObtenerFacturasNoImpresas;

        }
        [Authorize(Roles = "Administrador , Empleado")]
        [HttpPost("LlenarColaImpresion")]
        public IActionResult LlenarColaImpresion()
        {
            try
            {
                _repository.LlenarColaImpresion();
                return Ok("Factura Impresa y Actualizada");

            }
            catch (Exception ex)
            {
                return BadRequest($"Error al Imprimir y Actualizar: {ex.Message}");
            }
        }
    }
}
