using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.MODEL;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace WebAPI.DATAS.Repository
{
    public class InvoiceREPOSITORY
    {
        public NodoINVOICE Inicio { get; set; }
        private NodoINVOICE Fin { get; set; }
        public void LlenarColaImpresion()
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("ObtenerFacturasNoImpresas", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        INVOICE iNVOICE = new INVOICE
                        {
                            Id_Factura = Convert.ToInt32(dataReader["Id_Factura"].ToString()),
                            Id_venta = Convert.ToInt32(dataReader["Id_venta"].ToString()),
                            Nombre_Negocio = dataReader["Nombre_Negocio"].ToString(),
                            Direccion = dataReader["Direccion"].ToString(),
                            Telefono_Negocio = dataReader["Telefono_Negocio"].ToString(),
                            Fecha = (DateTime)dataReader["Fecha"],
                            
                            
                        };
                        LlenarCola(iNVOICE);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al Cargar las Fcturas" + ex.Message);
                }
            }
        }
        private void LlenarCola(INVOICE iNVOICE)
        {
            NodoINVOICE nuevoNodo = new NodoINVOICE(iNVOICE);
            if (Fin == null)
            {
                Inicio = nuevoNodo;
                Fin = nuevoNodo;
            }
            else
            {
                Fin.Siguiente = nuevoNodo;
                Fin = nuevoNodo;
            }
        }
        public List<INVOICE> ObtenerFacturasNoImpresas()
        {
            List<INVOICE> ListInvoice = new List<INVOICE>();
            NodoINVOICE Reciente = Inicio;
            while(Reciente != null)
            {
                ListInvoice.Add(Reciente.iNVOICE);
                Reciente = Reciente.Siguiente;
            }
            return ListInvoice;
        }
        public void MostrarColaImpresion()
        {
            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("MostrarColaImpresion", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dataReader = cmd.ExecuteReader();
                    while (dataReader.Read())
                    {
                        INVOICE iNVOICE = new INVOICE
                        {
                            Id_Factura = Convert.ToInt32(dataReader["Id_Factura"].ToString()),
                            Id_venta = Convert.ToInt32(dataReader["Id_venta"].ToString()),
                            Nombre_Negocio = dataReader["Nombre_Negocio"].ToString(),
                            Direccion = dataReader["Direccion"].ToString(),
                            Telefono_Negocio = dataReader["Telefono_Negocio"].ToString(),
                            Fecha = (DateTime)dataReader["Fecha"],

                        };
                        LlenarCola(iNVOICE);
                    }

                }
                catch (Exception ex)
                {
                    throw new Exception("Error al Cargar las Facturas" + ex.Message);
                }
            }
        }


    }
}
