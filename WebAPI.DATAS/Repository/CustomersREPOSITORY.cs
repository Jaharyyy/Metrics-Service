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
                            Id_Empleados = Convert.ToInt32(dataReader["Id_Empleados"]),
                            Nombre = dataReader["Nombre"].ToString(),
                            Apellido = dataReader["Apellido"].ToString(),
                            Telefono = dataReader["Telefono"].ToString(),
                            Direccion = dataReader["Direccion"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"])
                        });
                    }

                    return ListCustomers;
                }
                catch
                {
                    return null;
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
            bool result = true;

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Personalizar comando a la BD 
                    SqlCommand cmd = new SqlCommand("insertarClientes", connection);
                    cmd.Parameters.AddWithValue("Id_Cliente", cUSTOMERS.Id_Cliente);
                    cmd.Parameters.AddWithValue("Empleados_Id", cUSTOMERS.Id_Empleados);
                    cmd.Parameters.AddWithValue("Nombre", cUSTOMERS.Nombre);
                    cmd.Parameters.AddWithValue("Apellido", cUSTOMERS.Apellido);
                    cmd.Parameters.AddWithValue("Direccion", cUSTOMERS.Direccion);
                    cmd.Parameters.AddWithValue("Telefono", cUSTOMERS.Telefono);
                    cmd.Parameters.AddWithValue("Estado", cUSTOMERS.Estado);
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



    }
}
