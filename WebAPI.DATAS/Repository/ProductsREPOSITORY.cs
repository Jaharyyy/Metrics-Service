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
    public class ProductsREPOSITORY
    {
        public List<PRODUCTS> seleccionarProductosPorEstado(bool estado)
        {
            List<PRODUCTS> ListProductos = new List<PRODUCTS>();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("seleccionartodoslosProdutosPorEstado", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Estado", estado);

                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        ListProductos.Add(new PRODUCTS()
                        {
                            Id_Productos = Convert.ToInt32(dataReader["Id_Productos"].ToString()),
                            Nombre_Producto = dataReader["Nombre_Producto"].ToString(),
                            Cantidad_Existente = Convert.ToInt32(dataReader["Cantidad_Existente"].ToString()),
                            Precio = Convert.ToDecimal(dataReader["Precio"].ToString()),
                            categoria_Id = Convert.ToInt32(dataReader["categoria_Id"].ToString()),
                            Estado = Convert.ToBoolean(dataReader["Estado"].ToString())
                        });
                    }

                    return ListProductos;
                }
                catch
                {
                    return null;
                }
            }
        }

        public PRODUCTS obtenerProductosporID(int id)
        {
            PRODUCTS pRODUCTS = new PRODUCTS();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("obtenerProductosporID", connection);
                    cmd.Parameters.AddWithValue("Id_Productos", id);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        pRODUCTS.Id_Productos = Convert.ToInt32(dataReader["Id_Productos"].ToString());
                        pRODUCTS.Nombre_Producto = dataReader["Nombre_Producto"].ToString();
                        pRODUCTS.Cantidad_Existente = Convert.ToInt32(dataReader["Cantidad_Existente"].ToString());
                        pRODUCTS.Precio = Convert.ToDecimal(dataReader["Precio"].ToString());
                        pRODUCTS.categoria_Id = Convert.ToInt32(dataReader["categoria_Id"].ToString());
                        pRODUCTS.Estado = Convert.ToBoolean(dataReader["Estado"].ToString());
                    }

                    return pRODUCTS;
                    connection.Close();
                }
                catch
                {
                    pRODUCTS = null;
                    return pRODUCTS;
                }
            }
        }
        public bool insertarProductos(PRODUCTS pRODUCTS)
        {
            bool result = true;

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    SqlCommand cmd = new SqlCommand("insertarProductos", connection);
                    cmd.Parameters.AddWithValue("Nombre_Producto", pRODUCTS.Nombre_Producto);
                    cmd.Parameters.AddWithValue("Cantidad_Existente", pRODUCTS.Cantidad_Existente);
                    cmd.Parameters.AddWithValue("Precio", pRODUCTS.Precio);
                    cmd.Parameters.AddWithValue("categoria_Id", pRODUCTS.categoria_Id);
                    cmd.Parameters.AddWithValue("Estado", pRODUCTS.Estado);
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
        public bool desactivarProducto(int id)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("desactivarProducto", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id_Productos", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        public bool activarProducto(int id)
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("activarProductos", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id_Productos", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // Agrega esto para ver el error real
                    Console.WriteLine("ERROR SP eliminarClientes: " + ex.Message);
                    throw; // Lanza la excepción para que el controlador la vea
                }
            }
        }
    }
}




