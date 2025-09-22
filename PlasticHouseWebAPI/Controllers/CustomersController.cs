using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DATA.REPOSITORY;
using WebAPI.MODEL;

namespace PlasticHouseWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {

       
        CustomersREPOSITORY Repository = new CustomersREPOSITORY();

        [Authorize(Policy = "Administrador")]
        [HttpGet("obtenerClientesActivos")]
        public List<CUSTOMERS> obtenerClientesActivos()
        {
            var clientes = Repository.seleccionarClientesPorEstado(true);
            return clientes;
        }

        [Authorize(Policy = "Administrador")]
        [HttpGet("obtenerClientesInactivos")]
        public List<CUSTOMERS> obtenerClientesInactivos()
        {
            var clientes = Repository.seleccionarClientesPorEstado(false);
            return clientes;
        }

        //[Authorize(Policy = "Administrador")]
        //[HttpGet("seleccionarClienteporID")]
        //public CUSTOMERS seleccionarClienteporID(int id)
        //{
        //    var cUSTOMERS = Repository.seleccionarClienteporID(id);
        //    return cUSTOMERS;
        //}

        [Authorize(Policy = "Administrador")]
        [HttpPost("insertarClientes")]
        public bool insertarClientes(CUSTOMERS cUSTOMERS)
        {
            var result = Repository.insertarClientes(cUSTOMERS);
            return result;
        }

        [Authorize(Policy = "Administrador")]
        [HttpPut("desactivarCliente/{id}")]
        public bool desactivarCliente(int id)
        {
            var result = Repository.desactivarCliente(id);
            return result;
        }

        [Authorize(Policy = "Administrador")]
        [HttpPut("activarCliente/{id}")]
        public bool activarCliente(int id)
        {
            var result = Repository.activarCliente(id);
            return result;
        }





    }
}
