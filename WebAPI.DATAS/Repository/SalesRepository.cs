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

    public class SalesRepository
    {
        // NOTA: Se asume que la clase DBConnection existe y tiene el método Connect()

        public IEnumerable<SALE> Obtener_Ventas()
        {
            var sales = new Dictionary<int, SALE>();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                SqlCommand command = new SqlCommand("Obtener_Ventas", connection);
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int Id_Venta = (int)reader["Id_Venta"];
                        if (!sales.ContainsKey(Id_Venta))
                        {
                            var sale = new SALE
                            {
                                Id_Venta = Id_Venta,
                                Nombre_Cliente = reader["Nombre_Cliente"].ToString(),
                                Fecha_venta = (DateTime)reader["Fecha_venta"],
                                Detalle_Venta = new List<SALEDETAIL>()
                            };
                            sales[Id_Venta] = sale;
                        }

                        var detail = new SALEDETAIL
                        {
                            Nombre_Producto = reader["Nombre_Producto"].ToString(),
                            Cantidad = (int)reader["Cantidad"],
                            Precio_Unitario = (decimal)reader["Precio_Unitario"],
                            Linea_Total = (decimal)reader["Linea_Total"]
                        };

                        sales[Id_Venta].Detalle_Venta.Add(detail);
                    }
                }
            }

            return sales.Values;
        }

        // filtro por cliente
        public IEnumerable<SALE> Obtener_VentasPorCliente(int Id_Cliente)
        {
            var sales = new Dictionary<int, SALE>();
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                SqlCommand command = new SqlCommand("Obtener_VentasPorCliente", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Id_Cliente", Id_Cliente);

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int Id_Venta = (int)reader["Id_Venta"];
                        if (!sales.ContainsKey(Id_Venta))
                        {
                            var sale = new SALE
                            {
                                Id_Venta = Id_Venta,
                                Id_Cliente = (int)reader["Id_Cliente"],
                                Nombre_Cliente = reader["Nombre_Cliente"].ToString(),
                                Fecha_venta = (DateTime)reader["Fecha_venta"],
                                Detalle_Venta = new List<SALEDETAIL>()
                            };
                            sales[Id_Venta] = sale;
                        }

                        var detail = new SALEDETAIL
                        {
                            Nombre_Producto = reader["Nombre_Producto"].ToString(),
                            Cantidad = (int)reader["Cantidad"],
                            Precio_Unitario = (decimal)reader["Precio_Unitario"],
                            Linea_Total = (decimal)reader["Linea_Total"]
                        };

                        sales[Id_Venta].Detalle_Venta.Add(detail);
                    }
                }
            }
            return sales.Values;
        }


        // 1. MÉTODO SÍNCRONO (Para la aplicación móvil)
        public SaleResponseDTO insertar_venta(CreateSaleDTO sale, List<CreateSaleDetailDTO> saleDetail)
        {
            var response = new SaleResponseDTO();

            try
            {
                using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
                {
                    SqlCommand cmd = new SqlCommand("sp_InsertarVenta_v2", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id_Cliente", sale.Id_Cliente);
                    cmd.Parameters.AddWithValue("@Fecha_Venta", sale.Fecha_venta);

                    var outputParam = cmd.Parameters.Add("@Id_VentaGenerada", SqlDbType.Int);
                    outputParam.Direction = ParameterDirection.Output;

                    // Crear tabla con los productos de la venta
                    var saleDetailsTable = new DataTable();
                    saleDetailsTable.Columns.Add("Id_Productos", typeof(int));
                    saleDetailsTable.Columns.Add("Cantidad", typeof(int));

                    foreach (var detail in saleDetail)
                    {
                        saleDetailsTable.Rows.Add(detail.Id_Productos, detail.Cantidad);
                    }

                    var saleDetailsParam = cmd.Parameters.AddWithValue("@Detalle_Venta", saleDetailsTable);
                    saleDetailsParam.SqlDbType = SqlDbType.Structured;
                    saleDetailsParam.TypeName = "dbo.Detalle_VentaType";


                    connection.Open(); // SÍNCRONO
                    cmd.ExecuteNonQuery(); // SÍNCRONO

                    int ventaGenerada = Convert.ToInt32(cmd.Parameters["@Id_VentaGenerada"].Value);

                    if (ventaGenerada > 0)
                    {
                        response.StatusCode = HttpStatusCode.OK;
                        response.Result = true;
                        response.Message = new List<string> { $"Venta registrada exitosamente con {saleDetail.Count} productos. ID: {ventaGenerada}" };
                        return response;
                    }
                    else
                    {
                        response.StatusCode = HttpStatusCode.BadRequest;
                        response.Result = false;
                        response.Message = new List<string> { "La venta no se pudo registrar" };
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Result = false;
                response.Message = new List<string> { $"Error: {ex.Message}" };
                return response;
            }
        }

        // 2. MÉTODO ASÍNCRONO (Para el nuevo endpoint CreateSale)
        public async Task<SaleResponseDTO> InsertarVentaAsync(CreateSaleDTO sale, List<CreateSaleDetailDTO> saleDetail)
        {
            var response = new SaleResponseDTO();

            try
            {
                using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
                {
                    SqlCommand cmd = new SqlCommand("sp_InsertarVenta_v2", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id_Cliente", sale.Id_Cliente);
                    cmd.Parameters.AddWithValue("@Fecha_Venta", sale.Fecha_venta);

                    var outputParam = cmd.Parameters.Add("@Id_VentaGenerada", SqlDbType.Int);
                    outputParam.Direction = ParameterDirection.Output;

                    // Crear tabla con los productos de la venta
                    var saleDetailsTable = new DataTable();
                    saleDetailsTable.Columns.Add("Id_Productos", typeof(int));
                    saleDetailsTable.Columns.Add("Cantidad", typeof(int));

                    foreach (var detail in saleDetail)
                    {
                        saleDetailsTable.Rows.Add(detail.Id_Productos, detail.Cantidad);
                    }

                    var saleDetailsParam = cmd.Parameters.AddWithValue("@Detalle_Venta", saleDetailsTable);
                    saleDetailsParam.SqlDbType = SqlDbType.Structured;
                    saleDetailsParam.TypeName = "dbo.Detalle_VentaType";


                    await connection.OpenAsync(); // ASÍNCRONO
                    await cmd.ExecuteNonQueryAsync(); // ASÍNCRONO

                    int ventaGenerada = Convert.ToInt32(cmd.Parameters["@Id_VentaGenerada"].Value);

                    if (ventaGenerada > 0)
                    {
                        response.StatusCode = HttpStatusCode.OK;
                        response.Result = true;
                        response.Message = new List<string> { $"Venta registrada exitosamente con {saleDetail.Count} productos. ID: {ventaGenerada}" };
                        return response;
                    }
                    else
                    {
                        response.StatusCode = HttpStatusCode.BadRequest;
                        response.Result = false;
                        response.Message = new List<string> { "La venta no se pudo registrar" };
                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                response.StatusCode = HttpStatusCode.InternalServerError;
                response.Result = false;
                response.Message = new List<string> { $"Error: {ex.Message}" };
                return response;
            }
        }
    }
}