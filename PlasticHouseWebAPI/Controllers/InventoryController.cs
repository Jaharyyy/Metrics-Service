using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DATAS.Repository;
using WebAPI.MODEL;

namespace PlasticHouseWebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController
    {
        InventoryREPOSITORY Repository = new InventoryREPOSITORY();

        [Authorize(Policy = "Administrador")]
        [HttpGet("obtenerInventario")]
        public List<INVENTORY> obtenerInventario()
        {
            var LisInventario = Repository.obtenerInventario();
            return LisInventario;
        }
    }
}
