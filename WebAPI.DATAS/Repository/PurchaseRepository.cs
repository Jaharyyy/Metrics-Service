using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using WebAPI.MODEL;
using WebAPI.MODEL.DTO;

namespace WebAPI.DATAS.Repository
{
    public class PurchaseRepository
    {

            //Insertar compra
            public PurchaseResponseDTO insertar_Compra(PurchaseDTO purchase, List<PurchaseDetailDTO> purchaseDetails)
            {
                bool result = false;
                var response = new PurchaseResponseDTO();

                try
                {
                    using (SqlConnection conn = new SqlConnection(DBConnection.Connect()))
                    {
                        SqlCommand cmd = new SqlCommand("insertar_Compra", conn);
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Id_Proveedor", purchase.Id_Proveedor);
                        cmd.Parameters.AddWithValue("@Fecha_Compra", purchase.Fecha_Compra);

                        cmd.Parameters.Add("Result", SqlDbType.Bit).Direction = ParameterDirection.Output;

                        //Creacion de objeto para capturar los detalles de la compra
                        //este corresponde con PurchaseDetailsType » tabla de tipo definido por el usuario
                        DataTable detailsTable = new DataTable();
                        detailsTable.Columns.Add("Id_Productos", typeof(int));
                        detailsTable.Columns.Add("Cantidad", typeof(int));
                        detailsTable.Columns.Add("Precio_Unitario", typeof(decimal));

                        //Captura de los detalles de compra
                        foreach (var detail in purchaseDetails)
                        {
                            detailsTable.Rows.Add(detail.Id_Productos, detail.Cantidad, detail.Precio_Unitario);
                        }

                        //Paso del detailsTable como parametro al comando
                        SqlParameter detailsParam = cmd.Parameters.AddWithValue("Detalle_Compra", detailsTable);
                        detailsParam.SqlDbType = SqlDbType.Structured;
                        detailsParam.TypeName = "dbo.Detalle_CompraType";

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        result = Convert.ToBoolean(cmd.Parameters["Result"].Value);

                        if (result == true)
                        {
                            response.StatusCode = HttpStatusCode.OK;
                            response.Result = true;
                            response.Message = new List<string> { "Purchase was saved successfully" };
                            return response;
                        }
                        else
                        {
                            response.StatusCode = HttpStatusCode.BadRequest;
                            response.Result = false;
                            response.Message = new List<string> { "Purchase was not saved. An error occurred." };
                            return response;
                        }

                    }
                }
                catch (Exception ex)
                {
                    response.StatusCode = HttpStatusCode.BadRequest;
                    response.Result = false;
                    response.Message = new List<string> { $"An error occurred: {ex}" };
                    return response;
                }
            }


            //Obtener registros de compras
            public IEnumerable<PURCHASE> Obtener_Compras()
            {
                var purchases = new Dictionary<int, PURCHASE>();

                using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
                {
                    SqlCommand command = new SqlCommand("Obtener_Compras", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int Id_compra = (int)reader["Id_compra"];
                            if (!purchases.ContainsKey(Id_compra))
                            {
                                var purchase = new PURCHASE
                                {
                                    Id_compra = Id_compra,
                                    Nombre_Negocio = reader["Nombre_Negocio"].ToString(),
                                    Fecha_Compra = (DateTime)reader["Fecha_Compra"],
                                    Detalle_Compra = new List<PURCHASEDETAIL>()
                                };
                                purchases[Id_compra] = purchase;
                            }

                            var detail = new PURCHASEDETAIL
                            {
                                Nombre_Producto = reader["Nombre_Producto"].ToString(),
                                Cantidad = (int)reader["Cantidad"],
                                Precio_Unitario = (decimal)reader["Precio_Unitario"],
                                Linea_Total = (decimal)reader["Linea_Total"]
                            };
                            purchases[Id_compra].Detalle_Compra.Add(detail);
                        }
                    }
                }

                return purchases.Values;

            }
        
    }
}
