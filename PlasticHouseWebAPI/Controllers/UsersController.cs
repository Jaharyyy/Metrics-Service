using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DATAS.Repository;
using WebAPI.MODEL;
using WebAPI.MODEL.DTO;
using Microsoft.Extensions.Logging; // Mantener este using
using System;
using System.Linq;

namespace PlasticHouseWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserRepository _userRepository;
        private readonly ILogger<UsersController> _logger; // Añadir ILogger

        // Constructor corregido para inyectar ILogger
        public UsersController(UserRepository userRepository, ILogger<UsersController> logger)
        {
            _userRepository = userRepository;
            _logger = logger; // Asignar logger
        }


        // EndPoint de usuarios 
        [HttpGet]
        [Authorize(Policy = "ADMINISTRADOR")]
        public ActionResult<List<USERS>> ObtenerUsuario()
        {
            var usuarios = _userRepository.ObtenerUsuario();
            if (usuarios == null)
            {
                return NotFound("No hay");
            }
            return Ok(usuarios);
        }

        // EndPoint de REGISTRO DE USUARIO
        [Authorize(Policy = "ADMINISTRADOR")]
        [HttpPost("RegisterNewUser")]
        public UserResponseDTO RegisterNewUser(UserRegisterDTO user)
        {
            var result = _userRepository.RegisterNewUser(user);
            return result;
        }


        // EndPoint de AUTENTICACION DE USUARIO (Alternativo)
        [HttpPost("AuthenticateUser")]
        public UserResponseDTO AuthenticateUser(UserLoginDTO user)
        {
            var result = _userRepository.AuthenticateUser(user);
            return result;
        }

        // EndPoint de Login (Corregido para manejar todas las rutas de código)
        //[HttpPost("Login")]
        //public IActionResult Login([FromBody] UserLoginDTO loginDto)
        //{
        //    var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

        //    if (loginDto == null)
        //    {
        //        // RUTA DE RETORNO 1: Datos nulos
        //        _logger.LogWarning("SECURITY METRIC: Failed Login Attempt (Null Data). IP: {IPAddress}", ipAddress);
        //        return BadRequest("Datos de inicio de sesión requeridos.");
        //    }

        //    try
        //    {
        //        // **Llamamos al repositorio para autenticar y obtener el token/respuesta**
        //        var result = _userRepository.AuthenticateUser(loginDto);

        //        if (result != null && result.Result)
        //        {
        //            // RUTA DE RETORNO 2: Autenticación exitosa
        //            // Suponemos que el DTO ya trae el token generado.
        //            return Ok(result);
        //        }
        //        else
        //        {
        //            // RUTA DE RETORNO 3: Autenticación fallida
        //            _logger.LogWarning(
        //                "SECURITY METRIC: Failed Login Attempt. Username: {Username}, Message: {Message}, IP: {IPAddress}",
        //                loginDto.Username,
        //                result?.Errors.FirstOrDefault() ?? "Credenciales inválidas.",
        //                ipAddress
        //            );
        //            return Unauthorized(result);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // RUTA DE RETORNO 4: Error interno del servidor
        //        _logger.LogError(ex, "SERVER ERROR: Error durante el proceso de autenticación para el usuario: {Username}", loginDto.Username);
        //        return StatusCode(500, new { message = "Error interno del servidor durante la autenticación." });
        //    }
        //}
    }
}