using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using WebAPI.DATAS;
using WebAPI.MODEL;
using WebAPI.MODEL.DTO;
using WebAPI.MODEL.Security;

namespace WebAPI.DATA.REPOSITORY
{
    public class EmployeesREPOSITORY
    {

        //private readonly ApplicationDbContext _context;

        //public EmployeesREPOSITORY(ApplicationDbContext context)
        //{
        //    _context = context;
        //}
        //METODO PARA OBTENER UNA LISTA DE TODOS LOS EMPLEADOS
        public static List<EMPLOYEES> seleccionarEmpleadosPorEstado(bool estado)
        {
            List<EMPLOYEES> listEmployees = new List<EMPLOYEES>();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("seleccionartodoslosEmpleadosPorEstado", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Estado", estado);

                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        listEmployees.Add(new EMPLOYEES()
                        {
                            Id_Empleados = Convert.ToInt32(dataReader["Id_Empleados"].ToString()),
                            Nombre = dataReader["Nombre"].ToString(),
                            Apellido = dataReader["Apellido"].ToString(),
                            Telefono = dataReader["Telefono"].ToString(),
                            Numero_Cedula = dataReader["Numero_Cedula"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"].ToString()),
                            Rol = Convert.ToInt16(dataReader["Id_Rol"].ToString())
                        });
                    }
                    return listEmployees;
                }

                catch
                {
                    return new List<EMPLOYEES>();
                }
            }
        }

        //Metodo para obtener un Empleado por su ID
        public EMPLOYEES obtenerEmpleado(int id)
        {
            // Instancia donde guardar el Empleado traido de la BD
            EMPLOYEES eMPLOYEES = new EMPLOYEES();

            //Acceder a la BD
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    //Llamar y utilizar el obtenerEmpleado usando la clase sqlcommand
                    SqlCommand cmd = new SqlCommand("obtenerEmpleado", connection);
                    cmd.Parameters.AddWithValue("Id_Empleados", id);
                    cmd.CommandType = CommandType.StoredProcedure;

                    //Almacenar los registros obtenidos en n DataReader
                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        eMPLOYEES.Id_Empleados = Convert.ToInt32(dataReader["Id_Empleados"].ToString());
                        eMPLOYEES.Nombre = dataReader["Nombre"].ToString();
                        eMPLOYEES.Apellido = dataReader["Apellido"].ToString();
                        eMPLOYEES.Telefono = dataReader["Telefono"].ToString();
                        eMPLOYEES.Numero_Cedula = dataReader["Numero_Cedula"].ToString();
                        eMPLOYEES.Estado = Convert.ToBoolean(dataReader["Estado"].ToString());
                    }

                    return eMPLOYEES;
                    connection.Close();
                }
                catch
                {
                    eMPLOYEES = null;
                    return eMPLOYEES;
                }
            }
        }
        //Insertar un nuevo Registro para Empleados 
        public bool insertarEmpleados(EMPLOYEES eMPLOYEES)
        {
            bool result = true;

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Personalizar comando a la BD 
                    SqlCommand cmd = new SqlCommand("insertarEmpleados", connection);
                    cmd.Parameters.AddWithValue("Id_Empleado", eMPLOYEES.Id_Empleados);
                    cmd.Parameters.AddWithValue("Nombre", eMPLOYEES.Nombre);
                    cmd.Parameters.AddWithValue("Apellido", eMPLOYEES.Apellido);
                    cmd.Parameters.AddWithValue("Telefono", eMPLOYEES.Telefono);
                    cmd.Parameters.AddWithValue("Numero_Cedula", eMPLOYEES.Numero_Cedula);
                    cmd.Parameters.AddWithValue("Estado", eMPLOYEES.Estado);
                    cmd.Parameters.AddWithValue("Id_Rol", eMPLOYEES.Rol);
                    cmd.CommandType = CommandType.StoredProcedure;

                    //Tipo de ejecucion que se hara en la BD
                    cmd.ExecuteNonQuery();

                    return result;
                    connection.Close();
                }
                catch
                {
                    result = false;
                    return result;
                }
            }
        }
        //Metodo para eliminar un registro de Empleados
        public bool desactivarEmpleado(int id)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("desactivarEmpleado", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id_Empleados", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        public bool activarEmpleado(int id)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("activarEmpleado", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id_Empleados", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al activar empleado: " + ex.ToString());
                    return false;
                }

            }
        }


        // Actualizar un empleado existente
        //public EmployeesResponseDTO UpdateEmployee(UserRoleDTO dataRole)
        //{
        //    var response = new EmployeesResponseDTO();
        //    try
        //    {
        //        var role = _context.Empleados.Find(dataRole.Id_Empleados);
        //        if (role == null)
        //        {
        //            response.StatusCode = HttpStatusCode.NotFound;
        //            response.Result = false;
        //            response.Message = new List<string> { $"Empleado with ID = {dataRole.Id_Empleado} was not found." };
        //            return response;
        //        }

        //        if (_context.Roles.Any(r => r.Nombre_Rol == dataRole.Nombre_Rol))
        //        {
        //            response.StatusCode = HttpStatusCode.BadRequest;
        //            response.Result = false;
        //            response.Message = new List<string> { $"The '{dataRole.Nombre_Rol}' role already exists" };
        //            return response;
        //        }

        //        role.Nombre_Rol = dataRole.Nombre_Rol;
        //        _context.SaveChanges();

        //        response.StatusCode = HttpStatusCode.OK;
        //        response.Result = true;
        //        response.Message = new List<string> { $"Role with ID {dataRole.Id_Rol} was uptaded to '{dataRole.Nombre_Rol}'." };
        //        return response;
        //    }
        //    catch (Exception)
        //    {
        //        response.StatusCode = HttpStatusCode.BadRequest;
        //        response.Result = false;
        //        response.Message = new List<string> { $"An error occurred." };
        //        return response;
        //    }
        //}

    }
}
