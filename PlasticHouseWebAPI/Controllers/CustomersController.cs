using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DATA.REPOSITORY;
using WebAPI.MODEL;
using WebAPI.MODEL.DTO;

namespace PlasticHouseWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {

       
        CustomersREPOSITORY Repository = new CustomersREPOSITORY();

        [Authorize(Policy = "Administrador")]
        [HttpGet("obtenerClientesActivos")]
        public IActionResult obtenerClientesActivos()
        {
            var clientes = Repository.seleccionarClientesPorEstado(true);
            return Ok(clientes); // 🔹 Siempre 200 OK
        }

        [Authorize(Policy = "Administrador")]
        [HttpGet("obtenerClientesInactivos")]
        public IActionResult obtenerClientesInactivos()
        {
            var clientes = Repository.seleccionarClientesPorEstado(false);
            return Ok(clientes); // 🔹 Siempre 200 OK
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
        public IActionResult InsertarClientes(CustomerDTO cliente)
        {
            var entity = new CUSTOMERS
            {
                Nombre = cliente.Nombre,
                Apellido = cliente.Apellido,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion,
                Estado = cliente.Estado
            };

            var result = Repository.insertarClientes(entity);
            return Ok(result);
        }

        [Authorize(Policy = "Administrador")]
        [HttpPut("desactivarCliente/{id?}")]
        public bool desactivarCliente([FromRoute] int? id, [FromBody] CUSTOMERS? cliente)
        {
            int clienteId = id ?? cliente?.Id_Cliente ?? 0;
            if (clienteId <= 0) return false;

            var result = Repository.desactivarCliente(clienteId);
            return result;
        }


        [Authorize(Policy = "Administrador")]
        [HttpPut("activarCliente/{id}")]
        public bool activarCliente(int id)
        {
            var result = Repository.activarCliente(id);
            return result;
        }

        [Authorize(Policy ="Administrador")]
        [HttpPut("actualizarCliente")]
        public IActionResult ActualizarCliente([FromBody] CUSTOMERS cliente)
        {
            var resultado = Repository.actualizarCliente(cliente);

            if (resultado)
                return Ok(new { message = "Cliente actualizado correctamente" });
            else
                return BadRequest(new { message = "Error al actualizar el cliente" });
        }




    }
}
