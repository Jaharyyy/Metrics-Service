using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.MODEL.DTO;
using WebAPI.DATAS.Repository;
using WebAPI.MODEL;
using Microsoft.AspNetCore.Authorization;

namespace PlasticHouseWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchasesController : ControllerBase
    {
        private readonly PurchaseRepository _repository;

        public PurchasesController(PurchaseRepository repository)
        {
            _repository = repository;
        }

        [Authorize(Roles = "Administrador , Empleado")]
        [HttpGet("Obtener_Compras")]
        public IEnumerable<PURCHASE> Obtener_Compras()
        {
            var registers = _repository.Obtener_Compras();
            return registers;
        }


        [Authorize(Roles = "Administrador , Empleado")]
        [HttpPost("insertar_Compra")]
        public PurchaseResponseDTO insertar_Compra([FromBody] PurchaseDTO purchaseDto)
        {

            var purchase = new PurchaseDTO
            {
                Id_Proveedor = purchaseDto.Id_Proveedor,
                Fecha_Compra = purchaseDto.Fecha_Compra
            };

            var purchaseDetails = purchaseDto.Detalle_Compra.Select(d => new PurchaseDetailDTO
            {
                Id_Productos = d.Id_Productos,
                Cantidad = d.Cantidad,
                Precio_Unitario = d.Precio_Unitario
            }).ToList();

            var result = _repository.insertar_Compra(purchase, purchaseDetails);

            return result;
        }
    }
}
