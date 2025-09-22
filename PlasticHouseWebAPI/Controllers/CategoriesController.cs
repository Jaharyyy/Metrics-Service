using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.MODEL;
using Microsoft.AspNetCore.DataProtection.Repositories;
using WebAPI.DATAS.Repository;
using Microsoft.AspNetCore.Authorization;

namespace Web.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        //Instancia del repositorio donde estan los metodos de acceso
        CategoryRepository Repository = new CategoryRepository();

        //Punto final (endpoint)

        [Authorize(Roles = "Administrador,Empleado")]
        [HttpGet("obtenertodaslasCategorias")]
        public List<CATEGORY> obtenertodaslasCategorias()
        {
            var ListCategories = Repository.obtenertodaslasCategorias();
            return ListCategories;
        }



        [Authorize(Policy = "Empleado")]
        [HttpGet("obtenerCategoriaporID")]
        public CATEGORY obtenerCategoriaporID(int id)
        {
            var category = Repository.obtenerCategoriaporID(id);
            return category;
        }


        [Authorize(Policy = "Administrador")]
        [HttpPost("insertarCategorias")]
        public bool insertarCategorias(CATEGORY category)
        {
            var result = Repository.insertarCategorias(category);
            return result;
        }


        [Authorize(Policy = "Administrador")]
        [HttpDelete("eliminarCategoria")]
        public bool eliminarCategoria(int id)
        {
            var result = Repository.eliminarCategoria(id);
            return result;
        }
    }
}
