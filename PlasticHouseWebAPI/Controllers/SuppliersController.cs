using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DATA.REPOSITORY;
using WebAPI.MODEL;

namespace PlasticHouseWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : ControllerBase
    {
        //Instancia del repositorio donde estan los metodos de acceso
        SupplierREPOSITORY Repository = new SupplierREPOSITORY();

        [Authorize(Policy = "Administrador")]
        [HttpGet("obtenerProveedoresActivos")]
        public List<SUPPLIER> obtenerProveedoresActivos()
        {
            var proveedor = Repository.seleccionarProveedoresPorEstado(true);
            return proveedor;
        }

        [Authorize(Policy = "Administrador")]
        [HttpGet("obtenerProveedoresInactivos")]
        public List<SUPPLIER> obtenerProveedoresInactivos()
        {
            var proveedor = Repository.seleccionarProveedoresPorEstado(false);
            return proveedor;
        }

        //[Authorize(Policy = "Administrador")]
        //[HttpGet("obtenerProveedorporID")]
        //public SUPPLIER obtenerProveedorporID(int id)
        //{
        //    var sUPPLIER = Repository.obtenerProveedorporID(id);
        //    return sUPPLIER;
        //}

        [Authorize(Roles = "Administrador , Empleado")]
        [HttpPost("insertarProveedor")]
        public bool insertarProveedor(SUPPLIER sUPPLIER)
        {
            var result = Repository.insertarProveedor(sUPPLIER);
            return result;
        }

        [Authorize(Policy = "Administrador")]
        [HttpPut("desactivarProveedor/{id}")]
        public bool desactivarCliente(int id)
        {
            var result = Repository.desactivarProveedor(id);
            return result;
        }

        [Authorize(Policy = "Administrador")]
        [HttpPut("activarProveedor/{id}")]
        public bool activarCliente(int id)
        {
            var result = Repository.activarProveedor(id);
            return result;
        }

    }
}
