using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.DATAS;
using WebAPI.MODEL;

namespace WebAPI.DATA.REPOSITORY
{
    public class CustomersREPOSITORY
    {
        //METODO PARA OBTENER UNA LISTA DE TODOS LOS CLIENTES
        public List<CUSTOMERS> seleccionarClientesPorEstado(bool estado)
        {
            List<CUSTOMERS> ListCustomers = new List<CUSTOMERS>();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("seleccionartodoslosClientesPorEstado", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Estado", estado);

                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        ListCustomers.Add(new CUSTOMERS()
                        {
                            Id_Cliente = Convert.ToInt32(dataReader["Id_Cliente"]),
                            Nombre = dataReader["Nombre"].ToString(),
                            Apellido = dataReader["Apellido"].ToString(),
                            Telefono = dataReader["Telefono"].ToString(),
                            Direccion = dataReader["Direccion"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"])
                        });
                    }

                    return ListCustomers;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("❌ Error en seleccionarClientesPorEstado: " + ex.Message);
                    return new List<CUSTOMERS>(); // 🔹 Devuelve lista vacía, no null
                }
            }
        }


        public CUSTOMERS seleccionarClienteporID(int id)
        {
            
            CUSTOMERS cUSTOMERS = new CUSTOMERS();
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("seleccionarClienteporID", connection);
                    cmd.Parameters.AddWithValue("Id_Cliente", id);
                    cmd.CommandType = CommandType.StoredProcedure;

                   
                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        cUSTOMERS.Id_Cliente = Convert.ToInt32(dataReader["Id_Cliente"].ToString());
                        cUSTOMERS.Id_Empleados = Convert.ToInt32(dataReader["Empleados_Id"].ToString());
                        cUSTOMERS.Nombre = dataReader["Nombre"].ToString();
                        cUSTOMERS.Apellido = dataReader["Apellido"].ToString();
                        cUSTOMERS.Direccion = dataReader["Direccion"].ToString();
                        cUSTOMERS.Telefono = dataReader["Telefono"].ToString();
                        cUSTOMERS.Estado = Convert.ToBoolean(dataReader["Estado"].ToString());
                    }

                    return cUSTOMERS;
                    connection.Close();
                }
                catch
                {
                    cUSTOMERS = null;
                    return cUSTOMERS;
                }
            }
        }
        //Insertar un nuevo Registro para Cliente 
        public bool insertarClientes(CUSTOMERS cUSTOMERS)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("insertarClientes", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Parámetros (solo los que usás en el SP)
                    cmd.Parameters.AddWithValue("@Nombre", cUSTOMERS.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", cUSTOMERS.Apellido);
                    cmd.Parameters.AddWithValue("@Telefono", cUSTOMERS.Telefono);
                    cmd.Parameters.AddWithValue("@Direccion", cUSTOMERS.Direccion);
                    cmd.Parameters.AddWithValue("@Estado", cUSTOMERS.Estado);

                    // Ejecutar
                    int rows = cmd.ExecuteNonQuery();

                    // ✅ Retorna true si afectó al menos una fila
                    return rows > 0;
                }
                catch (Exception ex)
                {
                    // 🔥 Mostrar error exacto en consola y en la respuesta de Swagger
                    Console.WriteLine("❌ Error en insertarClientes: " + ex.Message);
                    throw new Exception($"Error al insertar cliente: {ex.Message}", ex);
                }
                finally
                {
                    connection.Close();
                }
            }
        }


        //Metodo para eliminar un registro de Clientes
        public bool desactivarCliente(int id)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("desactivarCliente", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id_Cliente", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        public bool activarCliente(int id)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("activarCliente", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id_Cliente", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }


        public bool actualizarCliente(CUSTOMERS cliente)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("actualizarCliente", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id_Cliente", cliente.Id_Cliente);
                    cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", cliente.Apellido);
                    cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                    cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion);
                    cmd.Parameters.AddWithValue("@Estado", cliente.Estado);

                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }



    }
}
