using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL
{
    public class INVOICE_DETAILS
    {
        public int Id_Detalle_Factura { get; set; }
        public int Factura_Id { get; set; }
       public string Nombre_Negocio { get; set; }
        public string Direccion { get; set; }
        public string Telefono_Negocio { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; } = string.Empty; 
        public int Id_Productos { get; set; }
        public Decimal Precio_Unitario { get; set; }
        public decimal Total { get; set; }
        public string Secret { get; set; } = string.Empty;
    }
}
