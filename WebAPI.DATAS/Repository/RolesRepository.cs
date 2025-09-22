using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using WebAPI.MODEL.DTO;
using WebAPI.MODEL.Security;
using WebAPI.MODEL;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace WebAPI.DATAS.Repository
{
    public class RolesRepository
    {
        private readonly ApplicationDbContext _context;

        public RolesRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        //Obtener todos los roles
        public List<ROLE> GetAllRoles()
        {
            var response = new List<ROLE>();
            try
            {
                var roles = _context.Roles.ToList();

                foreach (var item in roles)
                {
                    response.Add(item);
                }
                return response;
            }
            catch
            {
                response = null;
                return response;
            }
        }

        // Crear un nuevo rol
        public RoleResponseDTO CreateRole(string roleName)
        {
            var response = new RoleResponseDTO();
            try
            {
                if (_context.Roles.Any(r => r.Nombre_Rol == roleName))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Result = false;
                    response.Message = new List<string> { $"The '{roleName}' role already exists" };
                    return response;
                }

                var role = new ROLE { Nombre_Rol = roleName };
                _context.Roles.Add(role);
                _context.SaveChanges();

                response.StatusCode = HttpStatusCode.OK;
                response.Result = true;
                response.Message = new List<string> { $"The '{roleName}' role was created successfully" };
                return response;
            }
            catch (Exception)
            {
                response.StatusCode = HttpStatusCode.BadRequest;
                response.Result = false;
                response.Message = new List<string> { $"An error occurred." };
                return response;
            }
        }

        // Actualizar un rol existente
        public RoleResponseDTO UpdateRole(UserRoleDTO dataRole)
        {
            var response = new RoleResponseDTO();
            try
            {
                var role = _context.Roles.Find(dataRole.Id_Rol);
                if (role == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Result = false;
                    response.Message = new List<string> { $"Role with ID = {dataRole.Id_Rol} was not found." };
                    return response;
                }

                if (_context.Roles.Any(r => r.Nombre_Rol == dataRole.Nombre_Rol))
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Result = false;
                    response.Message = new List<string> { $"The '{dataRole.Nombre_Rol}' role already exists" };
                    return response;
                }

                role.Nombre_Rol = dataRole.Nombre_Rol;
                _context.SaveChanges();

                response.StatusCode = HttpStatusCode.OK;
                response.Result = true;
                response.Message = new List<string> { $"Role with ID {dataRole.Id_Rol} was uptaded to '{dataRole.Nombre_Rol}'." };
                return response;
            }
            catch (Exception)
            {
                response.StatusCode = HttpStatusCode.BadRequest;
                response.Result = false;
                response.Message = new List<string> { $"An error occurred." };
                return response;
            }
        }

        // Eliminar un rol
        public RoleResponseDTO DeleteRole(int roleId)
        {
            var response = new RoleResponseDTO();

            try
            {
                var role = _context.Roles.Find(roleId);
                if (role == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Result = false;
                    response.Message = new List<string> { $"Role with ID = {roleId} was not found." };
                    return response;
                }

                _context.Roles.Remove(role);
                _context.SaveChanges();

                response.StatusCode = HttpStatusCode.OK;
                response.Result = true;
                response.Message = new List<string> { $"Role with ID {roleId} was deleted." };
                return response;
            }
            catch
            {
                response.StatusCode = HttpStatusCode.BadRequest;
                response.Result = false;
                response.Message = new List<string> { $"An error occurred." };
                return response;
            }
        }

        //Asignación de rol
        public RoleResponseDTO AssignRole(int Id_Usuario, int Id_Rol)
        {
            var response = new RoleResponseDTO();
            try
            {
                var user = _context.Usuarios.Find(Id_Usuario);
                var role = _context.Roles.Find(Id_Rol);

                if (user == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Result = false;
                    response.Message = new List<string> { "User not found" };
                    return response;
                }

                if (role == null)
                {
                    response.StatusCode = HttpStatusCode.NotFound;
                    response.Result = false;
                    response.Message = new List<string> { "Role not found" };
                    return response;
                }

                var userRoleExists = _context.UserRoles.Any(ur => ur.Id_Usuario == Id_Usuario && ur.Id_Rol == Id_Rol);
                if (userRoleExists)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Result = false;
                    response.Message = new List<string> { "User already has this role assigned." };
                    return response;
                }

                var userRole = new USER_ROLE
                {
                    Id_Usuario = Id_Usuario,
                    Id_Rol = Id_Rol
                };

                _context.UserRoles.Add(userRole);
                _context.SaveChanges();

                response.StatusCode = HttpStatusCode.OK;
                response.Result = true;
                response.Message = new List<string> { "Role assigned succesfully" };
                return response;
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.BadRequest;
                response.Result = false;
                response.Message = new List<string> { $"An error has occurred: {ex}" };
                return response;
            }
        }

        //Obtener roles de usuarios
        public List<string> GetUserRoles(string userId)
        {
            var UserID = Convert.ToInt32(userId);
            var roles = (from ur in _context.UserRoles
                         join r in _context.Roles on ur.Id_Rol equals r.Id_Rol
                         where ur.Id_Usuario == UserID
                         select r.Nombre_Rol).ToList();
            return roles;
        }
    }
}