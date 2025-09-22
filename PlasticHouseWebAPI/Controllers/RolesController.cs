using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DATAS.Repository;
using WebAPI.MODEL.DTO;

namespace PlasticHouseWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class RolesController : ControllerBase
    {
        private readonly RolesRepository _roleRepository;
        public RolesController(RolesRepository rolesRepositor)
        {
            _roleRepository = rolesRepositor;
    
        }

        [Authorize(Policy = "Administrador")]
        [HttpGet("GetAll")]
            public IActionResult GetAll()
            {
                var roles = _roleRepository.GetAllRoles();
                return Ok(roles);
            }

        [Authorize(Policy = "Administrador")]
        [HttpPost("Create")]
            public RoleResponseDTO Create(string name)
            {
                var result = _roleRepository.CreateRole(name);
                return result;
            }

        [Authorize(Policy = "Administrador")]
        [HttpPost("Assign")]
        public RoleResponseDTO Assign(int Id_Usuario, int Id_Rol)
        {
            var result = _roleRepository.AssignRole(Id_Usuario, Id_Rol);
            return result;
        }

        [Authorize(Policy = "Administrador")]
        [HttpPut("Update")]
        public RoleResponseDTO Update(UserRoleDTO data)
        {
            var result = _roleRepository.UpdateRole(data);
            return result;
        }

        [Authorize(Policy = "Administrador")]
        [HttpDelete("Delete")]
            public RoleResponseDTO Delete(int id)
            {
                var result = _roleRepository.DeleteRole(id);
                return result;
            }
    }
}


