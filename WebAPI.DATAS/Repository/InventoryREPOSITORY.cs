using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.MODEL;

namespace WebAPI.DATAS.Repository
{
    public class InventoryREPOSITORY
    {
        public List<INVENTORY> obtenerInventario()
        {
            List<INVENTORY> Listinvetory = new List<INVENTORY>();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("obtenerInventario", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                                      Listinvetory.Add(new INVENTORY()
                                      {
                                          Id_Inventario = dataReader.GetInt32(0),
                                          Id_Productos = dataReader.GetInt32(1),
                                          Nombre_Producto = dataReader.GetString(2),
                                          Stock_Unitario = dataReader.GetInt32(3),
                                      });
                    }
                    return Listinvetory;
                    connection.Close();
                }
                catch
                {
                     Listinvetory = null;
                    return Listinvetory;
                }
            }
        }

    }
}
