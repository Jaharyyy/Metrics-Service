using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DATA.REPOSITORY;
using WebAPI.MODEL;

namespace PlasticHouseWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        //Instancia del repositorio donde estan los metodos de acceso
        EmployeesREPOSITORY Repository = new EmployeesREPOSITORY();

        //Punto final(endpoint)
        
        [Authorize(Policy = "Administrador")]
        [HttpGet("obtenerEmpleadosActivos")]
        public ActionResult<IEnumerable<EMPLOYEES>> obtenerEmpleadosActivos()
        {
            var empleados = EmployeesREPOSITORY.seleccionarEmpleadosPorEstado(true);
            return Ok (empleados ?? new List<EMPLOYEES>());
        }

        [Authorize(Policy = "Administrador")]
        [HttpGet("obtenerEmpleadosInactivos")]
        public List<EMPLOYEES> obtenerEmpleadosInactivos()
        {
            var empleados = EmployeesREPOSITORY.seleccionarEmpleadosPorEstado(false);
            return empleados;
        }


        [Authorize(Policy = "Administrador")]
        [HttpGet("obtenerEmpleado")]
        public ActionResult <EMPLOYEES> obtenerEmpleado(int id)
        {
            var eMPLOYEES = Repository.obtenerEmpleado(id);
            return eMPLOYEES;
        }

        [Authorize(Policy = "Administrador")]
        [HttpPost("insertarEmpleados")]
        public bool insertarEmpleados(EMPLOYEES eMPLOYEES)
        {
            var result = Repository.insertarEmpleados(eMPLOYEES);
            return result;
        }

        [Authorize(Policy = "Administrador")]
        [HttpPut("desactivarEmpleado/{id}")]
        public bool desactivarCliente(int id)
        {
            var result = Repository.desactivarEmpleado(id);
            return result;
        }

        [Authorize(Policy = "Administrador")]
        [HttpPut("activarEmpleado/{id}")]
        public bool activarEmpleado(int id)
        {
            var result = Repository.activarEmpleado(id);
            return result;
        }      }
}