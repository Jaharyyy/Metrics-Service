using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DATAS.Repository;
using WebAPI.MODEL;
using WebAPI.MODEL.DTO;

namespace PlasticHouseWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        UserRepository _userRepository;

        public UsersController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }


        //EndPoint de usuarios 
        [HttpGet]
        [Authorize (Policy = "ADMINISTRADOR")]
        public ActionResult <List<USERS>> ObtenerUsuario()
        {
            var usuarios = _userRepository.ObtenerUsuario();
            if (usuarios == null) 
            {
                return NotFound("No hay");
            }
            return Ok(usuarios);
        }

        //EndPoint de REGISTRO DE USUARIO
        [Authorize(Policy = "ADMINISTRADOR")]
        [HttpPost("RegisterNewUser")]
        public UserResponseDTO RegisterNewUser(UserRegisterDTO user)
        {
            var result = _userRepository.RegisterNewUser(user);

            return result;
        }


        //EndPoint de AUTENTICACION DE USUARIO
        [HttpPost("AuthenticateUser")]
        public UserResponseDTO AuthenticateUser(UserLoginDTO user)
        {
            var result = _userRepository.AuthenticateUser(user);

            return result;
        }
    }
}
