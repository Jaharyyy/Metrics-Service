using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.DATAS;
using WebAPI.MODEL;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebAPI.DATA.REPOSITORY
{
    public class SupplierREPOSITORY
    {
        public List<SUPPLIER> seleccionarProveedoresPorEstado(bool estado)
        {
            List<SUPPLIER> ListSuppliers = new List<SUPPLIER>();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("seleccionartodoslosProveedoresPorEstado", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Estado", estado);

                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        ListSuppliers.Add(new SUPPLIER()
                        {
                            Id_Proveedor = Convert.ToInt32(dataReader["Id_Proveedor"]),
                            Nombre_Negocio = dataReader["Nombre_Negocio"].ToString(),
                            Nombre = dataReader["Nombre"].ToString(),
                            Apellido = dataReader["Apellido"].ToString(),
                            Telefono = dataReader["Telefono"].ToString(),
                            Direccion = dataReader["Direccion"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"])
                        });
                    }

                    return ListSuppliers;
                }
                catch
                {
                    return null;
                }
            }
        }

        public SUPPLIER obtenerProveedorporID(int id)
        {
            
            SUPPLIER sUPPLIER = new SUPPLIER();
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("obtenerProveedorporID", connection);
                    cmd.Parameters.AddWithValue("Id_Proveedor", id);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        sUPPLIER.Id_Proveedor = Convert.ToInt32(dataReader["Id_Proveedor"].ToString());
                        sUPPLIER.Nombre_Negocio = dataReader["Nombre_Negocio"].ToString();
                        sUPPLIER.Nombre = dataReader["Nombre"].ToString();
                        sUPPLIER.Apellido = dataReader["Apellido"].ToString();
                        sUPPLIER.Telefono = dataReader["Telefono"].ToString();
                        sUPPLIER.Direccion = dataReader["Direccion"].ToString();
                        sUPPLIER.Estado = Convert.ToBoolean(dataReader["Estado"].ToString());


                    }

                    return sUPPLIER;
                    connection.Close();
                }
                catch
                {
                    sUPPLIER = null;
                    return sUPPLIER;
                }
            }
        }
        
        public bool insertarProveedor(SUPPLIER sUPPLIER)
        {
            bool result = true;

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("insertarProveedor", connection);
                    cmd.Parameters.AddWithValue("Nombre_Negocio", sUPPLIER.Nombre_Negocio);
                    cmd.Parameters.AddWithValue("Nombre", sUPPLIER.Nombre);
                    cmd.Parameters.AddWithValue("Apellido", sUPPLIER.Apellido);
                    cmd.Parameters.AddWithValue("Telefono", sUPPLIER.Telefono);
                    cmd.Parameters.AddWithValue("Direccion", sUPPLIER.Direccion);
                    cmd.Parameters.AddWithValue("Estado", sUPPLIER.Estado);
                    cmd.CommandType = CommandType.StoredProcedure;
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

        public bool desactivarProveedor(int id)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("desactivarProveedor", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id_Proveedor", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        public bool activarProveedor(int id)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("activarProveedor", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id_Proveedor", id);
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
