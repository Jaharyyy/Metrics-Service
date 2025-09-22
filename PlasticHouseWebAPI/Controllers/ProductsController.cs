using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DATA.REPOSITORY;
using WebAPI.MODEL;

namespace PlasticHouseWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        //Instancia del repositorio donde estan los metodos de acceso
        ProductsREPOSITORY Repository = new ProductsREPOSITORY();

        ////Punto final (endpoint)
        [Authorize(Policy = "Administrador")]
        [HttpGet("obtenerProductosActivos")]
        public List<PRODUCTS> obtenerProductosActivos()
        {
            var productos = Repository.seleccionarProductosPorEstado(true);
            return productos;
        }

        [Authorize(Policy = "Administrador")]
        [HttpGet("obtenerProductosInactivos")]
        public List<PRODUCTS> obtenerProductosInactivos()
        {
            var productos = Repository.seleccionarProductosPorEstado(false);
            return productos;
        }

        //[Authorize(Policy = "Administrador")]
        //[HttpGet("obtenerProductosporID")]
        //public PRODUCTS obtenerProductosporID(int id)
        //{
        //    var pRODUCTS = Repository.obtenerProductosporID(id);
        //    return pRODUCTS;
        //}

        [Authorize(Policy = "Administrador")]
        [HttpPost("insertarProductos")]
        public IActionResult insertarProductos([FromBody] PRODUCTS pRODUCTS)
        {
            var result = Repository.insertarProductos(pRODUCTS);
            if (result)
            {
                return Ok(pRODUCTS);
            }
            return BadRequest("No se pudo insertar el producto.");
        }


        [Authorize(Policy = "Administrador")]
        [HttpPut("desactivarProducto/{id}")]
        public bool desactivarProducto(int id)
        {
            var result = Repository.desactivarProducto(id);
            return result;
        }

        [Authorize(Policy = "Administrador")]
        [HttpPut("activarProducto/{id}")]
        public IActionResult activarProducto(int id)

        {
            try 
            {
                var result = Repository.activarProducto(id);
                if (result) 
                    return Ok(new { success = true, message = "Prod activado correctamente." });
                else
                    return NotFound(new { success = false, message = "No se encontró o no se pudo eliminar." });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }


    }
}
